import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { SEGMENTS } from '../../models/car';
import { CarDetail } from '../../models/carDetail';
import { CarService } from '../../services/car.service';
import { OfficeService } from '../../services/office.service';
import { Trip } from '../../trip';
import { CarImageComponent } from '../car-image/car-image.component';
import { TripFormComponent } from '../trip-form/trip-form.component';

@Component({
  selector: 'app-home',
  imports: [CurrencyPipe, RouterLink, CarImageComponent, TripFormComponent],
  templateUrl: './home.component.html',
})
export class HomeComponent {
  private readonly router = inject(Router);
  private readonly cars = signal<CarDetail[]>([]);

  protected readonly offices = inject(OfficeService).items;

  // Her sınıfın en uygun fiyatlı aracı.
  protected readonly segments = computed(() =>
    SEGMENTS.map((name) => this.cars().filter((car) => car.segment === name))
      .filter((cars) => cars.length)
      .map((cars) => cars.reduce((cheapest, car) => (car.dailyPrice < cheapest.dailyPrice ? car : cheapest))),
  );

  constructor() {
    inject(CarService).getCarDetails().subscribe((response) => this.cars.set(response.data));
  }

  search(trip: Trip) {
    this.router.navigate(['/cars'], { queryParams: trip });
  }
}
