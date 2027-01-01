using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests;

[Collection("Api")]
public class CatalogTests(ApiFixture api)
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];

    internal static async Task<int> AddBrand(HttpClient admin)
    {
        var name = Guid.NewGuid().ToString("N");
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("api/brands/add", new { BrandName = name })).StatusCode);
        return (await admin.GetData("api/brands/getallbrands")).EnumerateArray()
            .Single(b => b.GetProperty("brandName").GetString() == name).GetProperty("brandId").GetInt32();
    }

    private static object CarBody(int brandId, decimal price, int id = 0) => new
    {
        Id = id, BrandId = brandId, ColorId = 1, ModelName = "Model", ModelYears = 2020, DailyPrice = price, Descriptions = "Test aracı",
        Segment = "Orta", Transmission = "Otomatik", FuelType = "Dizel", Seats = 5, Luggage = 2,
        Deposit = 5000, DailyKmLimit = 300, MinDriverAge = 21, MinLicenseYears = 1
    };

    internal static async Task<JsonElement> AddCar(HttpClient admin, int brandId, decimal price = 500)
    {
        var response = await admin.PostAsJsonAsync("api/cars/add", CarBody(brandId, price));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var id = (await response.Json()).GetProperty("data").GetInt32();
        return (await admin.GetData("api/cars/getallcars")).EnumerateArray()
            .Single(c => c.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task Color_can_be_added_without_id()
    {
        var response = await (await api.Admin()).PostAsJsonAsync("api/colors/add", new { ColorName = "Turkuaz" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Car_changes_clear_the_cached_list()
    {
        var admin = await api.Admin();
        var brandId = await AddBrand(admin);
        var url = $"api/cars/getcarsbybrandid?brandId={brandId}";

        Assert.Equal(0, (await admin.GetData(url)).GetArrayLength());
        var car = await AddCar(admin, brandId);
        Assert.Equal(1, (await admin.GetData(url)).GetArrayLength());

        var updated = CarBody(brandId, 750, car.GetProperty("id").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("api/cars/update", updated)).StatusCode);
        Assert.Equal(750, (await admin.GetData(url))[0].GetProperty("dailyPrice").GetDecimal());

        Assert.Equal(HttpStatusCode.OK, (await admin.DeleteJson("api/cars/delete", updated)).StatusCode);
        Assert.Equal(0, (await admin.GetData(url)).GetArrayLength());
    }

    [Fact]
    public async Task Brand_in_use_cannot_be_deleted()
    {
        var admin = await api.Admin();
        var brandId = await AddBrand(admin);
        await AddCar(admin, brandId);
        var response = await admin.PostAsJsonAsync("api/brands/delete", new { BrandId = brandId });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Deleting_missing_car_returns_404()
    {
        var response = await (await api.Admin()).DeleteJson("api/cars/delete", new { Id = 999999 });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Real_image_is_stored_and_removed_with_the_car()
    {
        var admin = await api.Admin();
        var car = await AddCar(admin, await AddBrand(admin));
        var carId = car.GetProperty("id").GetInt32();

        async Task<string> Cover() => (await admin.GetData("api/cars/getcardetail")).EnumerateArray()
            .Single(c => c.GetProperty("id").GetInt32() == carId).GetProperty("imagePath").GetString();
        Assert.Null(await Cover());

        // Uzantı istemciden değil, dosyanın içeriğinden belirlenmeli.
        Assert.Equal(HttpStatusCode.OK, (await Upload(admin, carId, Png, "resim.html")).StatusCode);
        var path = (await admin.GetData($"api/carimages/getbycarid?carId={carId}"))[0].GetProperty("imagePath").GetString();
        Assert.EndsWith(".png", path);
        Assert.Equal(path, await Cover());
        Assert.True(File.Exists(Path.Combine(api.UploadPath, path)));

        Assert.Equal(HttpStatusCode.OK, (await admin.DeleteJson("api/cars/delete", new { Id = carId })).StatusCode);
        Assert.False(File.Exists(Path.Combine(api.UploadPath, path)));
    }

    [Fact]
    public async Task Single_image_can_be_deleted_with_json_body()
    {
        var admin = await api.Admin();
        var carId = (await AddCar(admin, await AddBrand(admin))).GetProperty("id").GetInt32();
        await Upload(admin, carId, Png, "a.png");
        var id = (await admin.GetData($"api/carimages/getbycarid?carId={carId}"))[0].GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("api/carimages/delete", new { Id = id })).StatusCode);
        Assert.Equal(0, (await admin.GetData($"api/carimages/getbycarid?carId={carId}")).GetArrayLength());
    }

    [Fact]
    public async Task Html_disguised_as_image_is_rejected()
    {
        var response = await Upload(await api.Admin(), 1, "<script>alert(1)</script>"u8.ToArray(), "resim.jpg");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Missing_image_is_rejected()
    {
        var form = new MultipartFormDataContent { { new StringContent("1"), "CarId" } };
        var response = await (await api.Admin()).PostAsync("api/carimages/add", form);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static Task<HttpResponseMessage> Upload(HttpClient client, int carId, byte[] content, string fileName)
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        return client.PostAsync("api/carimages/add", new MultipartFormDataContent
        {
            { new StringContent(carId.ToString()), "CarId" },
            { file, "ImageFile", fileName }
        });
    }
}
