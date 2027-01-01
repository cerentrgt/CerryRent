import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { adminGuard } from './guards/admin.guard';
import { loginGuard } from './guards/login.guard';

// Ana sayfa dışındaki sayfalar açıldıkça indirilir.
export const routes: Routes = [
  { path: '', pathMatch: 'full', title: 'CerryRent | Araç kiralama', component: HomeComponent },
  { path: 'cars', title: 'Araçlar | CerryRent', loadComponent: () => import('./components/car/car.component').then((m) => m.CarComponent) },
  { path: 'contact', title: 'Ofisler ve iletişim | CerryRent', loadComponent: () => import('./components/contact/contact.component').then((m) => m.ContactComponent) },
  { path: 'conditions', title: 'Kiralama koşulları | CerryRent', loadComponent: () => import('./components/conditions/conditions.component').then((m) => m.ConditionsComponent) },
  { path: 'photo-credits', title: 'Fotoğraf kaynakları | CerryRent', loadComponent: () => import('./components/photo-credits/photo-credits.component').then((m) => m.PhotoCreditsComponent) },
  { path: 'login', title: 'Giriş | CerryRent', loadComponent: () => import('./components/login/login.component').then((m) => m.LoginComponent) },
  { path: 'register', title: 'Kayıt | CerryRent', loadComponent: () => import('./components/register/register.component').then((m) => m.RegisterComponent) },
  { path: 'booking/:carId', title: 'Rezervasyon | CerryRent', loadComponent: () => import('./components/booking/booking.component').then((m) => m.BookingComponent), canActivate: [loginGuard] },
  { path: 'my-rentals', title: 'Rezervasyonlarım | CerryRent', loadComponent: () => import('./components/my-rentals/my-rentals.component').then((m) => m.MyRentalsComponent), canActivate: [loginGuard] },
  { path: 'profile', title: 'Hesabım | CerryRent', loadComponent: () => import('./components/profile/profile.component').then((m) => m.ProfileComponent), canActivate: [loginGuard] },
  {
    path: '',
    canActivate: [adminGuard],
    children: [
      { path: 'rentallist', title: 'Rezervasyonlar | CerryRent', loadComponent: () => import('./components/rental-list/rental-list.component').then((m) => m.RentalListComponent) },
      { path: 'messages', title: 'Mesajlar | CerryRent', loadComponent: () => import('./components/message-list/message-list.component').then((m) => m.MessageListComponent) },
      { path: 'customers', title: 'Müşteriler | CerryRent', loadComponent: () => import('./components/customer/customer.component').then((m) => m.CustomerComponent) },
      { path: 'carlist', title: 'Araç yönetimi | CerryRent', loadComponent: () => import('./components/car-list/car-list.component').then((m) => m.CarListComponent) },
      { path: 'cars/add', title: 'Araç ekle | CerryRent', loadComponent: () => import('./components/car-form/car-form.component').then((m) => m.CarFormComponent) },
      { path: 'cars/update/:carId', title: 'Araç düzenle | CerryRent', loadComponent: () => import('./components/car-form/car-form.component').then((m) => m.CarFormComponent) },
      { path: 'brandlist', title: 'Markalar | CerryRent', loadComponent: () => import('./components/brand-list/brand-list.component').then((m) => m.BrandListComponent) },
      { path: 'brands/add', title: 'Marka ekle | CerryRent', loadComponent: () => import('./components/brand-form/brand-form.component').then((m) => m.BrandFormComponent) },
      { path: 'brands/update/:brandId', title: 'Marka düzenle | CerryRent', loadComponent: () => import('./components/brand-form/brand-form.component').then((m) => m.BrandFormComponent) },
      { path: 'colorlist', title: 'Renkler | CerryRent', loadComponent: () => import('./components/color-list/color-list.component').then((m) => m.ColorListComponent) },
      { path: 'colors/add', title: 'Renk ekle | CerryRent', loadComponent: () => import('./components/color-form/color-form.component').then((m) => m.ColorFormComponent) },
      { path: 'colors/update/:colorId', title: 'Renk düzenle | CerryRent', loadComponent: () => import('./components/color-form/color-form.component').then((m) => m.ColorFormComponent) },
      { path: 'officelist', title: 'Ofisler | CerryRent', loadComponent: () => import('./components/office-list/office-list.component').then((m) => m.OfficeListComponent) },
      { path: 'extralist', title: 'Ek hizmetler | CerryRent', loadComponent: () => import('./components/extra-list/extra-list.component').then((m) => m.ExtraListComponent) },
    ],
  },
  // cars/add yukarıda kalmalı, yoksa burası yakalar.
  { path: 'cars/:carId', title: 'Araç | CerryRent', loadComponent: () => import('./components/car-detail/car-detail.component').then((m) => m.CarDetailComponent) },
  { path: '**', redirectTo: '' },
];
