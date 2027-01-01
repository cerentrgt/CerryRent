using System.Net;
using System.Net.Http.Json;

namespace Tests;

[Collection("Api")]
public class SiteTests(ApiFixture api)
{
    [Theory]
    [InlineData("offices", """{"name":"Test ofisi","city":"Bursa","address":"Adres","workingHours":"09:00 - 18:00"}""")]
    [InlineData("extras", """{"name":"Test hizmeti","price":50,"isPerDay":true,"maxQuantity":1}""")]
    public async Task Admin_can_add_update_and_delete(string resource, string json)
    {
        var admin = await api.Admin();
        var item = System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();
        var name = item["name"]!.GetValue<string>();
        async Task<List<int>> Ids(string wanted) => (await api.Anonymous().GetData($"api/{resource}/getall")).EnumerateArray()
            .Where(x => x.GetProperty("name").GetString() == wanted).Select(x => x.GetProperty("id").GetInt32()).ToList();

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync($"api/{resource}/add", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"api/{resource}/add", item)).StatusCode);
        item["id"] = Assert.Single(await Ids(name));
        item["name"] = name + " 2";
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"api/{resource}/update", item)).StatusCode);
        Assert.Single(await Ids(name + " 2"));
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"api/{resource}/delete", item)).StatusCode);
        Assert.Empty(await Ids(name + " 2"));
    }

    [Fact]
    public async Task Visitor_message_reaches_the_admin()
    {
        var text = Guid.NewGuid().ToString();
        var sent = await api.Anonymous().PostAsJsonAsync("api/contact/add", new { Name = "Ziyaretçi", Email = "z@test.local", Message = text });
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        var invalid = await api.Anonymous().PostAsJsonAsync("api/contact/add", new { Name = "Z", Email = "gecersiz", Message = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var admin = await api.Admin();
        var message = (await admin.GetData("api/contact/getall")).EnumerateArray().Single(m => m.GetProperty("message").GetString() == text);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("api/contact/delete", message)).StatusCode);
    }

    [Fact]
    public async Task Password_change_requires_the_old_password()
    {
        var user = await api.NewUser();
        var email = (await user.GetData("api/users/getme")).GetProperty("email").GetString();
        async Task<HttpStatusCode> Change(string old, string @new) =>
            (await user.PostAsJsonAsync("api/auth/changepassword", new { OldPassword = old, NewPassword = @new })).StatusCode;
        async Task<HttpStatusCode> Login(string password) =>
            (await api.Anonymous().PostAsJsonAsync("api/auth/login", new { Email = email, Password = password })).StatusCode;

        Assert.Equal(HttpStatusCode.BadRequest, await Change("yanlis-parola", "Yeni-Parola-1"));
        Assert.Equal(HttpStatusCode.BadRequest, await Change("Test-Password-1", "kisa"));
        Assert.Equal(HttpStatusCode.OK, await Change("Test-Password-1", "Yeni-Parola-1"));
        Assert.Equal(HttpStatusCode.BadRequest, await Login("Test-Password-1"));
        Assert.Equal(HttpStatusCode.OK, await Login("Yeni-Parola-1"));
    }

    [Theory]
    [InlineData("GET", "api/rentals/getmine")]
    [InlineData("POST", "api/rentals/reserve")]
    [InlineData("POST", "api/rentals/cancel?rentalId=1")]
    [InlineData("GET", "api/users/getme")]
    [InlineData("POST", "api/auth/changepassword")]
    public async Task Member_endpoint_rejects_anonymous(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method != "GET") request.Content = JsonContent.Create(new { });
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.Anonymous().SendAsync(request)).StatusCode);
    }
}
