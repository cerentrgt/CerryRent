using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Business.DependencyResolvers.Autofac;
using Core.DependencyResolvers;
using Core.Extensions;
using Core.Utilities.IoC;
using Core.Utilities.Security.Encryption;
using Core.Utilities.Security.JWT;
using DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

const int MinimumKeyBytes = 64; // HMAC-SHA512 en az 512 bit anahtar ister.

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container => container.RegisterModule(new AutofacBusinessModule()));

var generatedKey = false;
if (string.IsNullOrEmpty(builder.Configuration["TokenOptions:SecurityKey"]) && builder.Configuration.GetValue<bool>("TokenOptions:GenerateKey"))
{
    // Geliştirmede ve veritabanı her açılışta sıfırlanan deneme yayınında kullanılır. Uygulama yeniden başlayınca eski token'lar geçersiz olur.
    builder.Configuration["TokenOptions:SecurityKey"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(MinimumKeyBytes));
    generatedKey = true;
}

var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();
if (Encoding.UTF8.GetByteCount(tokenOptions?.SecurityKey ?? "") < MinimumKeyBytes)
{
    throw new InvalidOperationException(
        $"TokenOptions:SecurityKey en az {MinimumKeyBytes} bayt olmalı. Ortam değişkeni (TokenOptions__SecurityKey) veya user-secrets ile tanımlayın.");
}

builder.Services.AddControllers();

builder.Services.AddDbContextFactory<OtoKiralamaContext>(options =>
{
    var provider = builder.Configuration["Database:Provider"];
    var connectionString = builder.Configuration.GetConnectionString(provider ?? "");
    switch (provider)
    {
        case "SqlServer":
            options.UseSqlServer(connectionString);
            break;
        case "Sqlite":
            options.UseSqlite(connectionString);
            break;
        default:
            throw new InvalidOperationException($"Database:Provider 'SqlServer' veya 'Sqlite' olmalı, gelen: '{provider}'.");
    }
});

builder.Services.AddDependencyResolvers([new CoreModule()]);

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = tokenOptions.Issuer,
            ValidAudience = tokenOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
        };
    });

// [AllowAnonymous] ile açıkça açılmayan her endpoint giriş ister.
// Rol kontrolü Business katmanındaki SecuredOperation ile yapılır.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Parola denemelerini ve form spam'ini yavaşlatır: her IP adresi dakikada sınırlı sayıda istek gönderebilir.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("sensitive", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = httpContext.RequestServices.GetRequiredService<IConfiguration>().GetValue("RateLimit:PermitPerMinute", 10),
            Window = TimeSpan.FromMinutes(1)
        }));
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "CerryRent API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "api/auth/login cevabındaki token değeri"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

ServiceTool.SetProvider(app.Services);

if (generatedKey)
{
    app.Logger.LogWarning("TokenOptions:SecurityKey tanımlı değil, bu çalışma için geçici bir anahtar üretildi.");
}

if (app.Configuration.GetValue<bool>("Database:Initialize"))
{
    using var context = app.Services.GetRequiredService<IDbContextFactory<OtoKiralamaContext>>().CreateDbContext();
    DatabaseInitializer.Initialize(context, app.Configuration["SeedAdmin:Email"], app.Configuration["SeedAdmin:Password"]);
}

app.ConfigureCustomExceptionMiddleware();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
