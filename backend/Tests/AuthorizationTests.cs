using System.Net;
using System.Net.Http.Json;

namespace Tests;

[Collection("Api")]
public class AuthorizationTests(ApiFixture api)
{
    public static TheoryData<string, string> AdminEndpoints => new()
    {
        { "GET", "api/users/getall" }, { "DELETE", "api/users/delete" },
        { "GET", "api/customers/getall" },
        { "POST", "api/cars/add" }, { "POST", "api/cars/update" }, { "DELETE", "api/cars/delete" },
        { "POST", "api/brands/add" }, { "POST", "api/brands/update" }, { "POST", "api/brands/delete" },
        { "POST", "api/colors/add" }, { "POST", "api/colors/update" }, { "POST", "api/colors/delete" },
        { "POST", "api/carimages/deletebycarid?carId=1" }, { "POST", "api/carimages/delete" },
        { "GET", "api/rentals/getrentaldetails" },
        { "POST", "api/rentals/complete?rentalId=1" },
        { "POST", "api/offices/add" }, { "POST", "api/offices/update" }, { "POST", "api/offices/delete" },
        { "POST", "api/extras/add" }, { "POST", "api/extras/update" }, { "POST", "api/extras/delete" },
        { "GET", "api/contact/getall" }, { "POST", "api/contact/delete" },
    };

    private static HttpRequestMessage Request(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method != "GET") request.Content = JsonContent.Create(new { });
        return request;
    }

    [Theory, MemberData(nameof(AdminEndpoints))]
    public async Task Admin_endpoint_rejects_anonymous_and_normal_user(string method, string url)
    {
        var anonymous = await api.Anonymous().SendAsync(Request(method, url));
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        var user = await (await api.NewUser()).SendAsync(Request(method, url));
        Assert.Equal(HttpStatusCode.Forbidden, user.StatusCode);
    }

    [Theory]
    [InlineData("add")]
    [InlineData("update")]
    public async Task Image_upload_rejects_anonymous_and_normal_user(string action)
    {
        Task<HttpResponseMessage> Send(HttpClient client) => client.PostAsync(
            $"api/carimages/{action}", new MultipartFormDataContent { { new StringContent("1"), "CarId" } });

        Assert.Equal(HttpStatusCode.Unauthorized, (await Send(api.Anonymous())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await Send(await api.NewUser())).StatusCode);
    }

    [Theory]
    [InlineData("api/cars/getallcars")]
    [InlineData("api/cars/getcardetail")]
    [InlineData("api/cars/getbydailyprice")]
    [InlineData("api/cars/getcarsbybrandid?brandId=1")]
    [InlineData("api/brands/getallbrands")]
    [InlineData("api/colors/getallcolors")]
    [InlineData("api/carimages/getlist")]
    [InlineData("swagger/v1/swagger.json")]
    public async Task Public_endpoint_works_without_login(string url)
    {
        Assert.Equal(HttpStatusCode.OK, (await api.Anonymous().GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task User_list_does_not_contain_password_data()
    {
        var body = await (await api.Admin()).GetStringAsync("api/users/getall");
        Assert.Contains("admin@test.local", body);
        Assert.DoesNotContain("password", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task User_can_update_self_but_not_others()
    {
        var email = $"{Guid.NewGuid():N}@test.local";
        var registered = await api.Anonymous().PostAsJsonAsync("api/auth/register", ApiFixture.NewRegistration(email));
        var token = (await registered.Json()).GetProperty("token").GetString();
        var client = api.Anonymous();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);

        var users = (await (await api.Admin()).GetData("api/users/getall")).EnumerateArray().ToList();
        var own = users.Single(u => u.GetProperty("email").GetString() == email).GetProperty("id").GetInt32();
        var other = users.First(u => u.GetProperty("email").GetString() != email).GetProperty("id").GetInt32();
        object Body(int id) => new { Id = id, FirstName = "Yeni", LastName = "Ad", Email = email };

        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("api/users/update", Body(own))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("api/users/update", Body(other))).StatusCode);

        // Güncelleme parolayı bozmamalı.
        var login = await api.Anonymous().PostAsJsonAsync("api/auth/login", new { Email = email, Password = "Test-Password-1" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task Cors_allows_only_configured_origin()
    {
        async Task<bool> Allowed(string origin)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/cars/getallcars");
            request.Headers.Add("Origin", origin);
            return (await api.Anonymous().SendAsync(request)).Headers.Contains("Access-Control-Allow-Origin");
        }

        Assert.True(await Allowed("http://localhost:4201"));
        Assert.False(await Allowed("https://evil.example"));
    }
}
