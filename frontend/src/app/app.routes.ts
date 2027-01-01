import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { adminGuard } from './guards/admin.guard';
import { loginGuard } from './guards/login.guard';

// Ana sayfa dışındaki sayfalar açıldıkça indirilir.
export const routes: Routes = [
  { path: '', pathMatch: 'full', title: 'RentACar | Araç kiralama', component: HomeComponent },
  { path: 'cars', title: 'Araçlar | RentACar', loadComponent: () => import('./components/car/car.component').then((m) => m.CarComponent) },
  { path: 'contact', title: 'Ofisler ve iletişim | RentACar', loadComponent: () => import('./components/contact/contact.component').then((m) => m.ContactComponent) },
  { path: 'conditions', title: 'Kiralama koşulları | RentACar', loadComponent: () => import('./components/conditions/conditions.component').then((m) => m.ConditionsComponent) },
  { path: 'login', title: 'Giriş | RentACar', loadComponent: () => import('./components/login/login.component').then((m) => m.LoginComponent) },
  { path: 'register', title: 'Kayıt | RentACar', loadComponent: () => import('./components/register/register.component').then((m) => m.RegisterComponent) },
  { path: 'booking/:carId', title: 'Rezervasyon | RentACar', loadComponent: () => import('./components/booking/booking.component').then((m) => m.BookingComponent), canActivate: [loginGuard] },
  { path: 'my-rentals', title: 'Rezervasyonlarım | RentACar', loadComponent: () => import('./components/my-rentals/my-rentals.component').then((m) => m.MyRentalsComponent), canActivate: [loginGuard] },
  { path: 'profile', title: 'Hesabım | RentACar', loadComponent: () => import('./components/profile/profile.component').then((m) => m.ProfileComponent), canActivate: [loginGuard] },
  {
    path: '',
    canActivate: [adminGuard],
    children: [
      { path: 'rentallist', title: 'Rezervasyonlar | RentACar', loadComponent: () => import('./components/rental-list/rental-list.component').then((m) => m.RentalListComponent) },
      { path: 'messages', title: 'Mesajlar | RentACar', loadComponent: () => import('./components/message-list/message-list.component').then((m) => m.MessageListComponent) },
      { path: 'customers', title: 'Müşteriler | RentACar', loadComponent: () => import('./components/customer/customer.component').then((m) => m.CustomerComponent) },
      { path: 'carlist', title: 'Araç yönetimi | RentACar', loadComponent: () => import('./components/car-list/car-list.component').then((m) => m.CarListComponent) },
      { path: 'cars/add', title: 'Araç ekle | RentACar', loadComponent: () => import('./components/car-form/car-form.component').then((m) => m.CarFormComponent) },
      { path: 'cars/update/:carId', title: 'Araç düzenle | RentACar', loadComponent: () => import('./components/car-form/car-form.component').then((m) => m.CarFormComponent) },
      { path: 'brandlist', title: 'Markalar | RentACar', loadComponent: () => import('./components/brand-list/brand-list.component').then((m) => m.BrandListComponent) },
      { path: 'brands/add', title: 'Marka ekle | RentACar', loadComponent: () => import('./components/brand-form/brand-form.component').then((m) => m.BrandFormComponent) },
      { path: 'brands/update/:brandId', title: 'Marka düzenle | RentACar', loadComponent: () => import('./components/brand-form/brand-form.component').then((m) => m.BrandFormComponent) },
      { path: 'colorlist', title: 'Renkler | RentACar', loadComponent: () => import('./components/color-list/color-list.component').then((m) => m.ColorListComponent) },
      { path: 'colors/add', title: 'Renk ekle | RentACar', loadComponent: () => import('./components/color-form/color-form.component').then((m) => m.ColorFormComponent) },
      { path: 'colors/update/:colorId', title: 'Renk düzenle | RentACar', loadComponent: () => import('./components/color-form/color-form.component').then((m) => m.ColorFormComponent) },
      { path: 'officelist', title: 'Ofisler | RentACar', loadComponent: () => import('./components/office-list/office-list.component').then((m) => m.OfficeListComponent) },
      { path: 'extralist', title: 'Ek hizmetler | RentACar', loadComponent: () => import('./components/extra-list/extra-list.component').then((m) => m.ExtraListComponent) },
    ],
  },
  // cars/add yukarıda kalmalı, yoksa burası yakalar.
  { path: 'cars/:carId', title: 'Araç | RentACar', loadComponent: () => import('./components/car-detail/car-detail.component').then((m) => m.CarDetailComponent) },
  { path: '**', redirectTo: '' },
];
