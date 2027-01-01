using System;
using System.Linq;
using Core.Entities.Concrete;
using Core.Utilities.Security.Hashing;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public static class DatabaseInitializer
    {
        public static void Initialize(OtoKiralamaContext context, string adminEmail, string adminPassword)
        {
            // Migration'lar SQL Server için üretildi; SQLite'ta tablolar doğrudan modelden oluşturulur.
            if (context.Database.IsSqlite())
            {
                context.Database.EnsureCreated();
            }
            else
            {
                context.Database.Migrate();
            }

            SeedCatalog(context);

            if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            {
                SeedAdmin(context, adminEmail, adminPassword);
            }
        }

        private static void SeedCatalog(OtoKiralamaContext context)
        {
            if (!context.Offices.Any())
            {
                // Adres ve telefonlar uydurmadır.
                Office Office(string city, string name, string address, int number, string hours) =>
                    new() { City = city, Name = name, Address = address, Phone = $"0850 000 00 0{number}", WorkingHours = hours };

                context.Offices.AddRange(
                    Office("İstanbul", "İstanbul Havalimanı", "Dış Hatlar Geliş Katı, Kiralama Bankosu 12", 1, "Her gün 00:00 - 24:00"),
                    Office("İstanbul", "Kadıköy", "Örnek Mah. Sahil Cad. No: 24", 2, "Her gün 08:00 - 20:00"),
                    Office("Ankara", "Esenboğa Havalimanı", "İç Hatlar Geliş Katı, Kiralama Bankosu 5", 3, "Her gün 00:00 - 24:00"),
                    Office("İzmir", "Adnan Menderes Havalimanı", "İç Hatlar Geliş Katı, Kiralama Bankosu 8", 4, "Her gün 00:00 - 24:00"),
                    Office("Antalya", "Antalya Havalimanı", "Terminal 1 Geliş Katı, Kiralama Bankosu 3", 5, "Her gün 00:00 - 24:00"));
                context.SaveChanges();
            }

            if (!context.Extras.Any())
            {
                context.Extras.AddRange(
                    new Extra { Name = "Ek sürücü", Description = "Aracı ikinci bir kişi de kullanabilir.", Price = 200, IsPerDay = true, MaxQuantity = 2 },
                    new Extra { Name = "Bebek koltuğu", Description = "9-18 kg arası çocuklar için.", Price = 150, IsPerDay = true, MaxQuantity = 2 },
                    new Extra { Name = "Navigasyon", Description = "Türkiye haritası yüklü cihaz.", Price = 120, IsPerDay = true, MaxQuantity = 1 },
                    new Extra { Name = "Kar zinciri", Description = "Kiralama boyunca tek ücret.", Price = 400, IsPerDay = false, MaxQuantity = 1 });
                context.SaveChanges();
            }

            if (context.Brands.Any() || context.Colors.Any() || context.Cars.Any()) return;

            var brands = new[] { "Renault", "Fiat", "Volkswagen", "Toyota", "Peugeot", "BMW", "Hyundai", "Honda", "Mercedes-Benz", "Tesla" }
                .Select(name => new Brand { BrandName = name }).ToList();
            var colors = new[] { "Beyaz", "Siyah", "Gri", "Kırmızı", "Mavi" }
                .Select(name => new Color { ColorName = name }).ToList();
            context.AddRange(brands);
            context.AddRange(colors);
            context.SaveChanges();

            Car Car(string brand, string model, string color, int year, decimal price, string segment, string transmission, string fuel, int luggage)
            {
                var (deposit, age, license) = segment switch
                {
                    "Ekonomik" => (5000m, 21, 1),
                    "Orta" => (7500m, 23, 2),
                    "SUV" => (10000m, 25, 3),
                    _ => (20000m, 27, 5)
                };
                return new Car
                {
                    BrandId = brands.Single(b => b.BrandName == brand).BrandId,
                    ColorId = colors.Single(c => c.ColorName == color).ColorId,
                    ModelName = model,
                    ModelYears = year,
                    DailyPrice = price,
                    Descriptions = $"Klimalı, Bluetooth bağlantılı {brand} {model}",
                    Segment = segment,
                    Transmission = transmission,
                    FuelType = fuel,
                    Seats = 5,
                    Luggage = luggage,
                    Deposit = deposit,
                    DailyKmLimit = 300,
                    MinDriverAge = age,
                    MinLicenseYears = license
                };
            }

            var cars = new[]
            {
                Car("Renault", "Clio", "Beyaz", 2024, 1200, "Ekonomik", "Otomatik", "Benzin", 2),
                Car("Fiat", "Egea", "Kırmızı", 2023, 950, "Ekonomik", "Manuel", "Dizel", 3),
                Car("Peugeot", "208", "Mavi", 2024, 1250, "Ekonomik", "Otomatik", "Benzin", 2),
                Car("Hyundai", "i20", "Gri", 2024, 1150, "Ekonomik", "Manuel", "Benzin", 2),
                Car("Renault", "Megane", "Gri", 2024, 1600, "Orta", "Otomatik", "Dizel", 3),
                Car("Volkswagen", "Golf", "Siyah", 2025, 2100, "Orta", "Otomatik", "Benzin", 2),
                Car("Toyota", "Corolla", "Beyaz", 2025, 1850, "Orta", "Otomatik", "Hibrit", 3),
                Car("Honda", "Civic", "Kırmızı", 2024, 2000, "Orta", "Otomatik", "Benzin", 3),
                Car("Peugeot", "3008", "Gri", 2025, 2900, "SUV", "Otomatik", "Dizel", 4),
                Car("Toyota", "C-HR", "Kırmızı", 2024, 2600, "SUV", "Otomatik", "Hibrit", 3),
                Car("Volkswagen", "Tiguan", "Mavi", 2025, 3200, "SUV", "Otomatik", "Benzin", 4),
                Car("Hyundai", "Tucson", "Beyaz", 2025, 2950, "SUV", "Otomatik", "Dizel", 4),
                Car("BMW", "320i", "Siyah", 2025, 5200, "Üst", "Otomatik", "Benzin", 3),
                Car("BMW", "M4", "Mavi", 2024, 9500, "Üst", "Otomatik", "Benzin", 2),
                Car("Mercedes-Benz", "C 63", "Siyah", 2024, 9800, "Üst", "Otomatik", "Benzin", 2),
                Car("Tesla", "Model 3", "Beyaz", 2025, 4900, "Üst", "Otomatik", "Elektrik", 3)
            };
            context.Cars.AddRange(cars);
            context.SaveChanges();

            // Dosyalar WebAPI/wwwroot/uploads klasöründe.
            void Image(string model, string file) => context.CarImages.Add(
                new CarImage { CarId = cars.Single(c => c.ModelName == model).Id, ImagePath = file, Date = DateTime.Now });
            Image("Corolla", "f76e9826-4b14-4acc-8ce8-00f5de05a98d.jpg");
            Image("Civic", "8ed06364-1cf9-4ae9-a92a-1c3dccdb3ef7.jpg");
            Image("M4", "4856727b-76e5-464f-87fc-38da14148112.jpg");
            Image("C 63", "eba978a6-c981-4423-b62d-c7da05e5422c.jpg");
            context.SaveChanges();

            SeedActivity(context, cars);
        }

        // Yönetim sayfaları boş görünmesin diye örnek müşteri, rezervasyon ve mesajlar.
        private static void SeedActivity(OtoKiralamaContext context, Car[] cars)
        {
            var officeIds = context.Offices.OrderBy(o => o.Id).Select(o => o.Id).ToList();

            Customer Customer(string firstName, string lastName, string email, string company = null)
            {
                // Rastgele parola: bu hesaplarla giriş yapılamaz.
                HashingHelper.CreatePasswordHash(Guid.NewGuid().ToString(), out var hash, out var salt);
                var user = new User { FirstName = firstName, LastName = lastName, Email = email, PasswordHash = hash, PasswordSalt = salt, Status = true };
                context.Add(user);
                context.SaveChanges();
                var customer = new Customer { UserId = user.Id, CompanyName = company };
                context.Add(customer);
                context.SaveChanges();
                return customer;
            }

            var number = 1;
            void Rental(Customer customer, string driver, string model, int startDay, int days, int pickup, int dropoff, string status)
            {
                var car = cars.Single(c => c.ModelName == model);
                var start = DateTime.Today.AddDays(startDay).AddHours(10);
                context.Rentals.Add(new Rental
                {
                    Code = $"RCORNEK{number:00}",
                    Status = status,
                    CarId = car.Id,
                    CustomerId = customer.Id,
                    PickupOfficeId = officeIds[pickup],
                    ReturnOfficeId = officeIds[dropoff],
                    RentDate = start,
                    ReturnDate = start.AddDays(days),
                    CreatedAt = start.AddDays(-7),
                    TotalPrice = days * car.DailyPrice,
                    DriverName = driver,
                    DriverPhone = $"0500 000 00 {number:00}"
                });
                number++;
            }

            var ayse = Customer("Ayşe", "Örnek", "ayse@example.com");
            var mehmet = Customer("Mehmet", "Deneme", "mehmet@example.com", "Örnek Turizm Ltd.");
            var zeynep = Customer("Zeynep", "Test", "zeynep@example.com");

            Rental(ayse, "Ayşe Örnek", "Clio", -20, 4, 0, 0, RentalStatus.Completed);
            Rental(mehmet, "Mehmet Deneme", "Tiguan", -12, 5, 2, 2, RentalStatus.Completed);
            Rental(zeynep, "Zeynep Test", "320i", -3, 2, 3, 3, RentalStatus.Cancelled);
            Rental(mehmet, "Mehmet Deneme", "Megane", -2, 5, 1, 1, RentalStatus.Active);
            Rental(ayse, "Ayşe Örnek", "Tucson", -1, 4, 4, 4, RentalStatus.Active);
            Rental(zeynep, "Zeynep Test", "Civic", 3, 3, 3, 3, RentalStatus.Active);
            Rental(mehmet, "Mehmet Deneme", "M4", 6, 2, 0, 0, RentalStatus.Active);

            context.ContactMessages.AddRange(
                new ContactMessage { Name = "Ayşe Örnek", Email = "ayse@example.com", CreatedAt = DateTime.Now.AddDays(-2), Message = "Merhaba, Antalya ofisinden aldığım aracı İzmir'e bırakabilir miyim?" },
                new ContactMessage { Name = "Can Deneme", Email = "can@example.com", CreatedAt = DateTime.Now.AddHours(-5), Message = "Bir aylık kiralamada indirim yapıyor musunuz?" });
            context.SaveChanges();
        }

        private static void SeedAdmin(OtoKiralamaContext context, string email, string password)
        {
            if (context.Users.Any(u => u.Email == email)) return;

            var claim = context.OperationClaims.SingleOrDefault(c => c.Name == "admin");
            if (claim == null)
            {
                claim = new OperationClaim { Name = "admin" };
                context.Add(claim);
            }

            HashingHelper.CreatePasswordHash(password, out var hash, out var salt);
            var admin = new User
            {
                FirstName = "Admin",
                LastName = "Admin",
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Status = true
            };
            context.Add(admin);
            context.SaveChanges();

            context.Add(new UserOperationClaim { UserId = admin.Id, OperationClaimId = claim.Id });
            context.SaveChanges();
        }
    }
}
