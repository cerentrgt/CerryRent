<div align="center">

<img src="frontend/public/favicon.svg" alt="CerryRent logosu" width="88">

# CerryRent

**Araç arama, rezervasyon ve yönetim sayfaları olan fullstack araç kiralama sitesi**

[**Canlı siteyi aç →**](https://cerryrent.netlify.app)

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Angular 22](https://img.shields.io/badge/Angular-22-DD0031?logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)

<img src="docs/images/ana-sayfa.jpg" alt="CerryRent ana sayfası: ofis ve tarih arama kutusu, altında dört araç sınıfı" width="900">

</div>

> [!NOTE]
> Bu bir örnek projedir. Ofisler, fiyatlar ve müşteriler uydurmadır, gerçek kiralama yapılmaz. Canlı siteyi denerken gerçek bilgi girmeyin.
> Uzun süre kullanılmadıysa sunucunun uyanması bir dakika sürebilir.

## Neler yapılabiliyor?

| Kim | Ne yapabilir |
| --- | --- |
| **Ziyaretçi** | Ofis ve tarihe göre boş araçları arar, sonuçları süzer, toplam fiyatı görür, mesaj gönderir |
| **Üye** | Ek hizmet seçip rezervasyon yapar, rezervasyonlarını görür, alıştan 24 saat öncesine kadar iptal eder |
| **Yönetici** | Araç, resim, marka, renk, ofis ve ek hizmetleri düzenler, rezervasyonları yönetir, mesajları okur |

## Ekran görüntüleri

| Araç arama | Araç detayı |
| --- | --- |
| <img src="docs/images/araclar.jpg" alt="Seçilen tarihte müsait araçların listesi ve filtreler"> | <img src="docs/images/arac-detay.jpg" alt="Peugeot 208 detay sayfası, özellikler ve fiyat hesabı"> |
| **Rezervasyon** | **Yönetim** |
| <img src="docs/images/rezervasyon.jpg" alt="Ek hizmetler ve sürücü bilgileriyle rezervasyon sayfası"> | <img src="docs/images/yonetim.jpg" alt="Yöneticinin gördüğü rezervasyon listesi"> |

<details>
<summary>Telefonda nasıl görünüyor?</summary>
<br>
<img src="docs/images/mobil.jpg" alt="Ana sayfanın telefondaki görünümü" width="300">
</details>

## Kullanılan teknolojiler

| Bölüm | Teknoloji | Ne için kullanıldı |
| --- | --- | --- |
| **Frontend** | Angular 22, TypeScript | Sayfalar ve ekrandaki davranışlar |
| | Bootstrap 5, CSS | Görünüm ve telefona uyum |
| | RxJS | API istekleri |
| **Backend** | C#, .NET 10, ASP.NET Core Web API | Siteye veri veren API |
| | Entity Framework Core 10 | Veritabanı işlemleri |
| | Autofac | Bağımlılık yönetimi ve metotlara yetki, doğrulama, önbellek ekleme (AOP) |
| | FluentValidation | Gelen bilgilerin kontrolü |
| | JWT | Giriş ve yetkilendirme |
| | Swagger | API'yi tarayıcıdan deneme (yalnızca yerelde) |
| **Veritabanı** | SQLite | Kurulum gerektirmeyen veritabanı. Kod SQL Server'ı da destekler |
| **Test** | xUnit, Vitest | API ve site testleri |
| **Yayın** | Netlify, Render, Docker | Site Netlify'da, API Render'da çalışır |

## Nasıl çalışıyor?

```mermaid
flowchart LR
    A["Tarayıcı<br/>Angular sitesi"] -- "istek (/api)" --> B["WebAPI<br/>isteği karşılar"]
    subgraph Backend
        B --> C["Business<br/>kuralları uygular"] --> D["DataAccess<br/>okur ve yazar"]
    end
    D --> E[("Veritabanı")]
```

Fiyat, yaş şartı ve yetki kontrolü her zaman backend'de yapılır. Tarayıcıdan gelen fiyata güvenilmez.

```text
CerryRent
├── frontend/            Angular sitesi
│   └── src/app/
│       ├── components/  Sayfalar ve parçaları
│       └── services/    API'ye istek atan dosyalar
├── backend/             C# API
│   ├── WebAPI/          Adresler ve uygulama ayarları
│   ├── Business/        İş kuralları
│   ├── DataAccess/      Veritabanı işlemleri ve örnek veriler
│   ├── Entities/        Tabloların C# karşılığı
│   ├── Core/            Ortak araçlar: giriş, önbellek, doğrulama
│   └── Tests/           API testleri
├── baslat.cmd           Windows'ta ikisini birlikte açar
├── netlify.toml         Sitenin yayın ayarı
└── render.yaml          API'nin yayın ayarı
```

Ayrıntılar: [frontend/README.md](frontend/README.md) ve [backend/README.md](backend/README.md)

## Kendi bilgisayarında çalıştır

**Gerekenler:** [Git](https://git-scm.com), [.NET 10 SDK](https://dotnet.microsoft.com/download) ve [Node.js 24](https://nodejs.org). Veritabanı kurmak gerekmez.

```bash
git clone https://github.com/cerentrgt/CerryRent.git
```

### Windows

`CerryRent` klasöründeki **`baslat.cmd`** dosyasına çift tıkla. İki pencere açılır, hazır olunca tarayıcı http://localhost:4201 adresine gider. İlk açılış, paketler indiği için birkaç dakika sürebilir. Kapatmak için iki pencereyi kapat.

### macOS, Linux veya elle

Birinci terminalde API'yi aç:

```bash
cd CerryRent/backend
dotnet run --project WebAPI --launch-profile Sqlite
```

İkinci terminalde siteyi aç:

```bash
cd CerryRent/frontend
npm install
npm start
```

Sonra http://localhost:4201 adresine git. API'nin Swagger sayfası: https://localhost:5101/swagger

İlk açılışta örnek araçlar ve bir yönetici hesabı oluşur. Hesabın bilgileri [`appsettings.Development.json`](backend/WebAPI/appsettings.Development.json) dosyasındadır ve yalnızca yerelde geçerlidir.

### Testler

```bash
cd backend && dotnet test
```

```bash
cd frontend && npm test
```

## Yayınlama

Netlify C# çalıştırmadığı için site ve API ayrı yerlerde durur. `main` dalına gönderilen her değişiklik ikisini de yeniden yayınlar.

<details>
<summary>Kendi hesabında yayınlamak istersen</summary>

1. Bu repoyu kendi GitHub hesabına fork'la.
2. **API:** Render'da **New > Blueprint** ile repoyu seç. Ayarlar `render.yaml` dosyasından gelir. Bitince API adresini kopyala.
3. **Adres:** `frontend/public/_redirects` dosyasındaki iki satıra kendi API adresini yaz ve GitHub'a gönder.
4. **Site:** Netlify'da **Add new project > Import an existing project** ile repoyu seç ve **Deploy** de.

Yönetici parolasını Render üretir: servisin **Environment** sayfasında `SeedAdmin__Password`.

Ücretsiz Render planında API 15 dakika kullanılmayınca uyur. Diski kalıcı olmadığı için yeniden başlayınca yeni kayıtlar silinir ve örnek veriler geri gelir.

</details>

## Fotoğraflar

Araç fotoğrafları Wikimedia Commons'tandır. Fotoğrafçılar ve lisanslar [Fotoğraf kaynakları](https://cerryrent.netlify.app/photo-credits) sayfasında listelenir.

## Geliştiren

**Ceren Turgut** · [@cerentrgt](https://github.com/cerentrgt)
