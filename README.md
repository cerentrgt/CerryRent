# CerryRent

Ofis ve tarihe göre araç arama, ek hizmetli rezervasyon, üyelik ve yönetim sayfaları olan örnek bir araç kiralama sitesi. Veriler uydurmadır, gerçek kiralama yapılmaz.

| Klasör | Ne var | Teknolojiler |
| --- | --- | --- |
| [`frontend`](frontend) | Tarayıcıda çalışan site | Angular 22, TypeScript, Bootstrap 5 |
| [`backend`](backend) | Siteye veri veren API: fiyat, rezervasyon, yetki, veritabanı | C#, .NET 10, Entity Framework Core |

## Çalıştırma

Gerekenler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve [Node.js 24](https://nodejs.org)

Windows'ta `baslat.cmd` dosyasına çift tıklayın. API ve site ayrı pencerelerde açılır, sonra tarayıcı http://localhost:4201 adresine gider. Kapatmak için o iki pencereyi kapatın.

Yönetici hesabı `backend/WebAPI/appsettings.Development.json` dosyasındadır ve yalnızca yerel deneme içindir.

## Yayınlama

Netlify yalnızca siteyi yayınlar, C# çalıştırmaz. API ayrı bir sunucuda durur. Bu depo API için [Render](https://render.com) ayarlarını içerir.

1. **API:** Render'da **New > Blueprint** ile bu depoyu seçin. `render.yaml` gerisini ayarlar. Bitince API adresini kopyalayın (`https://….onrender.com`).
2. **Adres:** API adresi `https://cerryrent-api.onrender.com` değilse `frontend/public/_redirects` dosyasındaki iki satırda değiştirin ve GitHub'a gönderin.
3. **Site:** Netlify'da **Add new project > Import an existing project** ile bu depoyu seçin. Ayarları `netlify.toml` verir, **Deploy** yeterlidir.

Yayındaki yönetici parolasını Render üretir: servisin **Environment** sayfasında `SeedAdmin__Password`.

Ücretsiz Render planında API 15 dakika kullanılmayınca uyur ve ilk istekte yaklaşık bir dakikada uyanır. Diski kalıcı değildir: yeniden başlayınca rezervasyonlar ve yüklenen resimler silinir, örnek veriler geri gelir.

## Fotoğraflar

Örnek araçların fotoğrafları Wikimedia Commons'tandır. Fotoğrafçılar ve lisanslar sitedeki **Fotoğraf kaynakları** sayfasında ve [`photo-credits.component.ts`](frontend/src/app/components/photo-credits/photo-credits.component.ts) dosyasındadır.
