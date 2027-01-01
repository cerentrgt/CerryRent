using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Core.Utilities.Security.Hashing;

namespace Tests;

[Collection("Api")]
public class AuthTests(ApiFixture api)
{
    [Fact]
    public async Task Login_with_unknown_email_returns_message_instead_of_500()
    {
        var response = await api.Anonymous().PostAsJsonAsync("api/auth/login", new { Email = "yok@test.local", Password = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Kullanıcı bulunamadı", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("yanlis")]
    [InlineData(null)]
    public async Task Login_with_wrong_password_fails(string password)
    {
        var response = await api.Anonymous().PostAsJsonAsync("api/auth/login", new { Email = "admin@test.local", Password = password });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Same_email_cannot_register_twice()
    {
        var registration = ApiFixture.NewRegistration();
        Assert.Equal(HttpStatusCode.OK, (await api.Anonymous().PostAsJsonAsync("api/auth/register", registration)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await api.Anonymous().PostAsJsonAsync("api/auth/register", registration)).StatusCode);
    }

    [Fact]
    public async Task Invalid_registration_returns_validation_errors()
    {
        var response = await api.Anonymous().PostAsJsonAsync("api/auth/register",
            new { Email = "gecersiz", Password = "123", FirstName = "A", LastName = "B" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(2, (await response.Json()).GetProperty("Errors").GetArrayLength());
    }

    [Fact]
    public void Password_hash_round_trips()
    {
        HashingHelper.CreatePasswordHash("parola", out var hash, out var salt);
        Assert.True(HashingHelper.VerifyPasswordHash("parola", hash, salt));
        Assert.False(HashingHelper.VerifyPasswordHash("baska", hash, salt));
    }

    [Fact]
    public void Old_hmac_hashes_still_verify()
    {
        using var hmac = new HMACSHA512();
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes("parola"));
        Assert.True(HashingHelper.VerifyPasswordHash("parola", hash, hmac.Key));
        Assert.False(HashingHelper.VerifyPasswordHash("baska", hash, hmac.Key));
    }
}
