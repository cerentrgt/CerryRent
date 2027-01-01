using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace Tests;

// Her çalıştırmada geçici bir SQLite veritabanı ve geçici bir wwwroot ile gerçek API'yi ayağa kaldırır.
public class ApiFixture : WebApplicationFactory<Program>
{
    private const string AdminEmail = "admin@test.local";
    private const string Password = "Test-Password-1";

    private readonly string _root = Directory.CreateTempSubdirectory("cerryrent-tests-").FullName;

    public string UploadPath => Path.Combine(_root, "uploads");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseWebRoot(_root);
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("Database:Initialize", "true");
        builder.UseSetting("ConnectionStrings:Sqlite", $"Data Source={Path.Combine(_root, "test.db")}");
        builder.UseSetting("RateLimit:PermitPerMinute", "100000");
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", Password);
    }

    public HttpClient Anonymous() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    private JsonElement? _adminToken;

    public async Task<HttpClient> Admin()
    {
        if (_adminToken == null)
        {
            var response = await Anonymous().PostAsJsonAsync("api/auth/login", new { Email = AdminEmail, Password });
            _adminToken = (await response.Json()).GetProperty("data");
        }
        return WithToken(_adminToken.Value);
    }

    public async Task<HttpClient> NewUser()
    {
        var response = await Anonymous().PostAsJsonAsync("api/auth/register", NewRegistration());
        return WithToken(await response.Json());
    }

    public static object NewRegistration(string email = null) => new
    {
        Email = email ?? $"{Guid.NewGuid():N}@test.local",
        Password,
        FirstName = "Test",
        LastName = "User"
    };

    private HttpClient WithToken(JsonElement accessToken)
    {
        var client = Anonymous();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken.GetProperty("token").GetString());
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing || !Directory.Exists(_root)) return;
        SqliteConnection.ClearAllPools();
        Directory.Delete(_root, recursive: true);
    }
}

// ServiceTool statik olduğu için tüm API testleri tek bir uygulama örneğini paylaşır.
[CollectionDefinition("Api")]
public class ApiCollection : ICollectionFixture<ApiFixture>;

public static class HttpExtensions
{
    public static async Task<JsonElement> Json(this HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    public static async Task<JsonElement> GetData(this HttpClient client, string url) =>
        (await client.GetFromJsonAsync<JsonElement>(url)).GetProperty("data");

    public static Task<HttpResponseMessage> DeleteJson(this HttpClient client, string url, object body) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Delete, url) { Content = JsonContent.Create(body) });
}
