using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests;

[Collection("Api")]
public class RentalTests(ApiFixture api)
{
    private static readonly DateTime Start = DateTime.Today.AddDays(10).AddHours(10);

    private static object Request(int carId, DateTime from, DateTime to, int pickup = 1, int @return = 1,
        object[] extras = null, string birth = "1990-01-01", string license = "2010-01-01") => new
    {
        CarId = carId, PickupOfficeId = pickup, ReturnOfficeId = @return, RentDate = from, ReturnDate = to,
        Extras = extras ?? [], DriverName = "Test Sürücü", DriverPhone = "0555 000 00 00",
        DriverBirthDate = birth, DriverLicenseDate = license
    };

    private static async Task<HttpStatusCode> Reserve(HttpClient client, object request) =>
        (await client.PostAsJsonAsync("api/rentals/reserve", request)).StatusCode;

    // Testler aynı veritabanını paylaştığı için her test kendi aracını ekler.
    private async Task<int> AddCar()
    {
        var admin = await api.Admin();
        return (await CatalogTests.AddCar(admin, await CatalogTests.AddBrand(admin), 1000)).GetProperty("id").GetInt32();
    }

    private static async Task<JsonElement> OnlyRental(HttpClient client) =>
        Assert.Single((await client.GetData("api/rentals/getmine")).EnumerateArray());

    [Fact]
    public async Task Overlapping_rental_is_rejected_but_back_to_back_is_allowed()
    {
        var user = await api.NewUser();
        var car = await AddCar();
        Task<HttpStatusCode> Try(int from, int to) => Reserve(user, Request(car, Start.AddDays(from), Start.AddDays(to)));

        Assert.Equal(HttpStatusCode.OK, await Try(0, 5));
        Assert.Equal(HttpStatusCode.BadRequest, await Try(0, 5));
        Assert.Equal(HttpStatusCode.BadRequest, await Try(4, 6));
        Assert.Equal(HttpStatusCode.BadRequest, await Try(1, 2));
        Assert.Equal(HttpStatusCode.BadRequest, await Try(-1, 10));
        Assert.Equal(HttpStatusCode.OK, await Try(5, 7));
    }

    [Fact]
    public async Task Simultaneous_requests_book_the_car_once()
    {
        var user = await api.NewUser();
        var car = await AddCar();
        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Reserve(user, Request(car, Start, Start.AddDays(1)))));
        Assert.Single(results, HttpStatusCode.OK);
    }

    [Fact]
    public async Task Price_includes_started_days_extras_and_one_way_fee()
    {
        var car = await AddCar();
        var extras = (await api.Anonymous().GetData("api/extras/getall")).EnumerateArray().ToList();
        var daily = extras.First(e => e.GetProperty("isPerDay").GetBoolean() && e.GetProperty("maxQuantity").GetInt32() >= 2);
        var once = extras.First(e => !e.GetProperty("isPerDay").GetBoolean());
        var selection = new object[]
        {
            new { ExtraId = daily.GetProperty("id").GetInt32(), Quantity = 2 },
            new { ExtraId = once.GetProperty("id").GetInt32(), Quantity = 1 }
        };
        // 2 gün 1 saat, 3 gün sayılır.
        var request = Request(car, Start, Start.AddDays(2).AddHours(1), 1, 2, selection);

        var response = await api.Anonymous().PostAsJsonAsync("api/rentals/quote", request);
        var quote = (await response.Json()).GetProperty("data");
        var expected = 3 * 1000 + 3 * 2 * daily.GetProperty("price").GetDecimal() + once.GetProperty("price").GetDecimal() + 750;
        Assert.Equal(3, quote.GetProperty("days").GetInt32());
        Assert.Equal(expected, quote.GetProperty("total").GetDecimal());
        Assert.True(quote.GetProperty("isAvailable").GetBoolean());

        var user = await api.NewUser();
        Assert.Equal(HttpStatusCode.OK, await Reserve(user, request));
        var rental = await OnlyRental(user);
        Assert.Equal(expected, rental.GetProperty("totalPrice").GetDecimal());
        Assert.Equal(2, rental.GetProperty("extras").GetArrayLength());
        Assert.StartsWith("RC", rental.GetProperty("code").GetString());

        response = await api.Anonymous().PostAsJsonAsync("api/rentals/quote", request);
        Assert.False((await response.Json()).GetProperty("data").GetProperty("isAvailable").GetBoolean());
    }

    [Fact]
    public async Task Invalid_requests_are_rejected()
    {
        var user = await api.NewUser();
        var car = await AddCar();
        var end = Start.AddDays(1);
        object Extra(int quantity, int id = 1) => new { ExtraId = id, Quantity = quantity };

        Assert.All(new[]
        {
            await Reserve(user, new { }),
            await Reserve(user, Request(car, Start, Start.AddDays(-1))),
            await Reserve(user, Request(car, DateTime.Now.AddDays(-2), end)),
            await Reserve(user, Request(car, Start, Start.AddDays(91))),
            await Reserve(user, Request(999999, Start, end)),
            await Reserve(user, Request(car, Start, end, pickup: 999999)),
            await Reserve(user, Request(car, Start, end, extras: [Extra(99)])),
            await Reserve(user, Request(car, Start, end, extras: [Extra(-1)])),
            await Reserve(user, Request(car, Start, end, extras: [Extra(1), Extra(1)])),
            await Reserve(user, Request(car, Start, end, extras: [Extra(1, 999999)])),
            await Reserve(user, Request(car, Start, end, birth: $"{Start.Year - 19}-01-01")),
            await Reserve(user, Request(car, Start, end, license: $"{Start.AddMonths(-3):yyyy-MM-dd}")),
        }, status => Assert.Equal(HttpStatusCode.BadRequest, status));
        Assert.Equal(0, (await user.GetData("api/rentals/getmine")).GetArrayLength());
    }

    [Fact]
    public async Task Cancelled_rental_frees_the_car_and_others_cannot_cancel_it()
    {
        var owner = await api.NewUser();
        var other = await api.NewUser();
        var car = await AddCar();
        var request = Request(car, Start, Start.AddDays(3));
        var search = $"api/cars/getavailable?rentDate={Start:s}&returnDate={Start.AddDays(1):s}";
        async Task<bool> Listed() => (await api.Anonymous().GetData(search)).EnumerateArray()
            .Any(c => c.GetProperty("id").GetInt32() == car);

        Assert.True(await Listed());
        Assert.Equal(HttpStatusCode.OK, await Reserve(owner, request));
        Assert.False(await Listed());

        var rental = await OnlyRental(owner);
        Assert.True(rental.GetProperty("canCancel").GetBoolean());
        var url = $"api/rentals/cancel?rentalId={rental.GetProperty("id").GetInt32()}";
        Assert.Equal(HttpStatusCode.BadRequest, (await other.PostAsync(url, null)).StatusCode);
        Assert.Equal(0, (await other.GetData("api/rentals/getmine")).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, (await owner.PostAsync(url, null)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await owner.PostAsync(url, null)).StatusCode);

        Assert.True(await Listed());
        Assert.Equal(HttpStatusCode.OK, await Reserve(other, request));
    }

    [Fact]
    public async Task Customer_cannot_cancel_in_the_last_24_hours_but_admin_can()
    {
        var user = await api.NewUser();
        Assert.Equal(HttpStatusCode.OK, await Reserve(user, Request(await AddCar(), DateTime.Now.AddHours(5), DateTime.Now.AddDays(2))));
        var rental = await OnlyRental(user);
        Assert.False(rental.GetProperty("canCancel").GetBoolean());

        var url = $"api/rentals/cancel?rentalId={rental.GetProperty("id").GetInt32()}";
        Assert.Equal(HttpStatusCode.BadRequest, (await user.PostAsync(url, null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await (await api.Admin()).PostAsync(url, null)).StatusCode);
    }

    [Fact]
    public async Task Started_rental_can_be_completed_but_a_future_one_cannot()
    {
        var admin = await api.Admin();
        var user = await api.NewUser();
        var car = await AddCar();
        var start = DateTime.Now.AddSeconds(2);
        Assert.Equal(HttpStatusCode.OK, await Reserve(user, Request(car, start, start.AddDays(5))));
        var url = $"api/rentals/complete?rentalId={(await OnlyRental(user)).GetProperty("id").GetInt32()}";

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync(url, null)).StatusCode);
        await Task.Delay(TimeSpan.FromSeconds(2.5));
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync(url, null)).StatusCode);
        Assert.Equal("Completed", (await OnlyRental(user)).GetProperty("status").GetString());
        // Erken teslimden sonra kalan günler yeniden kiralanabilir.
        Assert.Equal(HttpStatusCode.OK, await Reserve(user, Request(car, start.AddDays(1), start.AddDays(2))));
    }
}
