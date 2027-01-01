# CerryRent API

Katmanlı mimariyle yazılmış bir araç kiralama API'si. Tarihe göre araç arama, ek hizmetli rezervasyon, iptal, ofisler, iletişim mesajları, araç yönetimi ve JWT ile üyelik içerir.

**Teknolojiler:** .NET 10, ASP.NET Core Web API, Entity Framework Core (SQL Server / SQLite), Autofac, FluentValidation, JWT, Swagger, xUnit

## Çalıştırma

Gereken: [.NET 10 SDK](https://dotnet.microsoft.com/download)

Windows'ta API'yi ve siteyi birlikte açmak için bir üst klasördeki `baslat.cmd` dosyasına çift tıklayın.

Yalnızca API için bir veritabanı seçip başlatın:

```powershell
# SQL Server LocalDB (Visual Studio ile gelir)
dotnet run --project WebAPI --launch-profile SqlServer

# Veritabanı kurmadan, SQLite ile
dotnet run --project WebAPI --launch-profile Sqlite
```

İlk açılışta tablolar, uydurma örnek veriler ve yönetici hesabı kendiliğinden oluşur. Yönetici e-postası ve parolası `WebAPI/appsettings.Development.json` dosyasındadır; yalnızca yerel deneme içindir, yayında kullanmayın. Swagger: https://localhost:5101/swagger

Tarayıcı sertifika uyarısı verirse bir kez `dotnet dev-certs https --trust` çalıştırın.

Korumalı endpoint'ler için `api/auth/login` cevabındaki `token` değerini Swagger'daki **Authorize** penceresine yapıştırın.

> Depoyu Windows'ta çok uzun bir yola klonlarsanız (260 karakter sınırı) SQLite kütüphanesi yüklenemez. Kısa bir klasör kullanın.

## Testler

```powershell
dotnet test
```

Testler gerçek API'yi geçici bir SQLite veritabanıyla ayağa kaldırır. SQL Server gerekmez.

## Katmanlar

| Proje | Görevi |
| --- | --- |
| `Core` | Projeden bağımsız altyapı: aspect'ler, JWT, parola özetleme, önbellek, hata yakalama, generic repository |
| `Entities` | Veritabanı nesneleri ve DTO'lar |
| `DataAccess` | EF Core context, migration'lar, sorgular, örnek veri |
| `Business` | İş kuralları, doğrulama ve yetki kontrolü |
| `WebAPI` | Controller'lar ve uygulama ayarları |
| `ConsoleUI` | Araç listesini konsola yazan küçük örnek (SQL Server) |
| `Tests` | API ve birim testleri |

Yetki, doğrulama ve önbellek, servis metotlarının üzerindeki attribute'larla eklenir (AOP):

```csharp
[SecuredOperation("car.add,admin", Priority = 1)]
[ValidationAspect(typeof(CarValidator), Priority = 2)]
[CacheRemoveAspect("ICarService.Get", Priority = 3)]
public IResult Add(Car car)
```

## Yetkiler

| Kim | Ne yapabilir |
| --- | --- |
| Herkes | Araç, ofis ve ek hizmetleri listeler, fiyat hesaplar (`rentals/quote`), mesaj gönderir (`contact/add`), kayıt olur, giriş yapar |
| Giriş yapan kullanıcı | Kendi bilgilerini ve parolasını günceller, rezervasyon yapar (`rentals/reserve`), kendi rezervasyonlarını görür ve alıştan 24 saat öncesine kadar iptal eder |
| `admin` | Tüm ekleme, güncelleme, silme ve listeleme işlemleri, araç teslim alma (`rentals/complete`) |

Ödeme ofiste alınır, API kart bilgisi istemez. Fiyatı her zaman API hesaplar: başlayan her 24 saat bir gündür.

## Ayarlar

| Ayar | Açıklama |
| --- | --- |
| `Database:Provider` | `SqlServer` veya `Sqlite` |
| `Database:Initialize` | Açılışta tabloları ve örnek veriyi oluşturur. Sadece Development'ta açık |
| `TokenOptions:SecurityKey` | JWT imza anahtarı, en az 64 bayt. `TokenOptions:GenerateKey` açık değilse zorunludur |
| `TokenOptions:GenerateKey` | Anahtar yoksa geçici bir anahtar üretir. Development'ta açık. Her açılışta oturumlar kapanır |
| `Rental:OneWayFee` | Aracı farklı ofise bırakma ücreti |
| `RateLimit:PermitPerMinute` | Bir IP adresinin dakikada yapabileceği giriş, kayıt, parola ve mesaj isteği. API bir proxy arkasındaysa önce `ForwardedHeaders` ayarlanmalıdır, yoksa herkes aynı adres sayılır |
| `Cors:AllowedOrigins` | API'yi çağırabilecek ön yüz adresleri |

Anahtar ve parolaları `appsettings.json` dosyasına yazmayın; user-secrets veya ortam değişkeni (`TokenOptions__SecurityKey`) kullanın.

## Migration

```powershell
dotnet tool restore
dotnet ef migrations add <Ad> -p DataAccess -s WebAPI
```

Migration'lar SQL Server içindir. SQLite'ta tablolar doğrudan modelden oluşturulur; model değişince `WebAPI/cerryrent.db` dosyasını silip yeniden başlatın.
