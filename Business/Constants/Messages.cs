using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Constants
{
    public static class Messages
    {

        public static string CarAdded = " Araç kayıt işlemi başarılı ";
        public static string CarDeleted = " Araç silme işlemi başarılı ";
        public static string CarUpdated = " Araç güncelleme işlemi başarılı ";
        public static string CarListed = "Arabalar listelendi";

       
        public static string RentalAdded = "Rezervasyonunuz oluşturuldu.";
        public static string RentalNotFound = "Kiralama bulunamadı.";


        public static string CustomerUpdated = "Müşteri guncelleme işlemi başarılı ";
        public static string CustomerDeleted = " Müşteri silme işlemi başarılı ";
        public static string CustomerAdded = "Müşteri ekleme işlemi başarılı ";
        public static string CustomerListed = "Müşteriler listelendi";
       
        public static string UserListed = "Kullanıcılar listelendi";
        public static string UserAdded = "Kullanıcı ekleme işlemi başarılı";
        public static string UserDeleted = "Kullanıcı silme işlemi başarılı";
        public static string UserUpdated = "Kullanıcı güncelleme işlemi başarılı";
        public static string UserNotFound = "Kullanıcı bulunamadı.";
        public static string UserRegistered = "Kayıt oldu.";
        public static string UserAlreadyExists = "Kullanıcı mevcut.";
        
        
        public static string CarImageAdded = "Araba resmi eklendi";
        public static string CarImageUpdated = "Araba resmi güncellendi";
        public static string CarImageDeleted = "Araba resmi silindi";
        public static string CarImagesCorrectErrors = "Araba resmi yüklenmiyor";
        public static string CarImagesDeleted = "Araç resimleri silindi!";
        public static string CarImageNotFound = "Araç resmi bulunamadı!";
        public static string CarImageCountExceeded = "Bir araca maksimum 5 resim eklenebilir!";


        public static string AuthorizationDenied = "Yetkin yok.";
        public static string CarNotFound = "Araç bulunamadı.";
        public static string OfficeNotFound = "Ofis bulunamadı.";
        public static string OfficeAdded = "Ofis eklendi.";
        public static string OfficeUpdated = "Ofis güncellendi.";
        public static string OfficeDeleted = "Ofis silindi.";
        public static string ExtraInvalid = "Seçilen ek hizmet veya adedi geçersiz.";
        public static string ExtraAdded = "Ek hizmet eklendi.";
        public static string ExtraUpdated = "Ek hizmet güncellendi.";
        public static string ExtraDeleted = "Ek hizmet silindi.";
        public static string ContactMessageAdded = "Mesajınız alındı.";
        public static string ContactMessageDeleted = "Mesaj silindi.";
        public static string RentalCancelled = "Rezervasyon iptal edildi.";
        public static string RentalCompleted = "Araç teslim alındı.";
        public static string RentalCannotBeCancelled = "Bu rezervasyon artık iptal edilemez. Lütfen bizimle iletişime geçin.";
        public static string RentalCannotBeCompleted = "Sadece başlamış ve aktif kiralamalar teslim alınabilir.";
        public static string PasswordChanged = "Parolanız değiştirildi.";
        public static string DatesInvalid = "İade, alış zamanından sonra olmalı.";
        public static string LoginRequired = "Giriş yapmalısınız.";
        public static string UserInactive = "Hesap aktif değil.";
        public static string CarNotAvailable = "Araç seçilen tarihlerde müsait değil.";
        public static string PasswordError = "Parola hatası.";
        public static string SuccessfulLogin = "Başarılı giriş.";
        public static string AccessTokenCreated = "Token oluşturuldu.";  
       
        public static string GetSuccessCarMessage = "Araç bilgisi / bilgileri getirildi.";
        public static string GetErrorCarMessage = "Araç bilgisi / bilgileri getirilemedi.";

       
        public static string BrandAdded = "Marka eklendi.";
        public static string BrandDelete = "Marka silindii..";
        public static string BrandNameInvalid = "Marka ismi geçersiz";
        public static string BrandUpdated = " Marka kayıt işlemi başarılı ";
        public static string BrandAddError = " Eklemek istediğiniz marka zaten mevcut.Farklı bir renk giriniz. ";

        public static string ColorDeleted = "Renginiz silindi";
        public static string ColorUpdated = "Renginiz güncellendi";
        public static string ColorAdded = "Renk ekleme işlemi başarılı ";
    }
}
