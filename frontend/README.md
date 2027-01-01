# CerryRent sitesi

[CerryRent API](../backend) için Angular ile yazılmış web sitesi.

**Teknolojiler:** Angular 22, TypeScript, Bootstrap 5, Vitest

## Çalıştırma

Gereken: [Node.js](https://nodejs.org) 22.22, 24.15 veya 26 ve üzeri

1. API'yi çalıştırın (`backend` klasöründe):

   ```powershell
   dotnet run --project WebAPI --launch-profile Sqlite
   ```

2. Ayrı bir terminalde, bu klasörde siteyi çalıştırın:

   ```powershell
   npm install
   npm start
   ```

3. http://localhost:4201 adresini açın.

Site `/api` ve `/uploads` isteklerini `https://localhost:5101` adresindeki API'ye yönlendirir. Adres `proxy.conf.json` dosyasında.

Yönetim menüsü yalnızca yönetici hesabıyla girince görünür. Hesabın nasıl açılacağı API'nin README dosyasında.

## Sayfalar

| Kim | Ne yapabilir |
| --- | --- |
| Herkes | Ofis ve tarihe göre araç arar, sonuçları süzer, toplam fiyatı ve koşulları görür, mesaj gönderir, kayıt olur |
| Giriş yapan kullanıcı | Ek hizmet seçip rezervasyon yapar (ödeme ofiste), rezervasyonlarını görür ve iptal eder, bilgilerini ve parolasını değiştirir |
| Yönetici | Rezervasyonları yönetir, araç teslim alır; araç, resim, marka, renk, ofis ve ek hizmetleri düzenler; mesajları ve müşterileri görür |

Resmi yüklenmemiş araçlar, sınıfına ve rengine uygun bir çizimle gösterilir.

## Testler

```powershell
npm test
```

## Yayınlama

`npm run build` çıktısı `dist/cerryrent/browser` klasörüne yazılır. Yayında `/api` ve `/uploads` istekleri `public/_redirects` dosyasındaki API adresine gider. Adımlar ana [README](../README.md#yayınlama) dosyasında.
