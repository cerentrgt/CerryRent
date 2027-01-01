import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SEGMENTS } from '../../models/car';
import { CarDetail } from '../../models/carDetail';
import { CarService } from '../../services/car.service';

@Component({
  selector: 'app-conditions',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './conditions.component.html',
})
export class ConditionsComponent {
  private readonly cars = signal<CarDetail[]>([]);

  // Tablo araç kayıtlarından çıkar, koşul değişince ayrıca güncellemek gerekmez.
  protected readonly rows = computed(() =>
    SEGMENTS.map((segment) => {
      const cars = this.cars().filter((car) => car.segment === segment);
      return {
        segment,
        count: cars.length,
        age: Math.min(...cars.map((car) => car.minDriverAge)),
        license: Math.min(...cars.map((car) => car.minLicenseYears)),
        deposit: Math.min(...cars.map((car) => car.deposit)),
        km: Math.min(...cars.map((car) => car.dailyKmLimit)),
      };
    }).filter((row) => row.count),
  );

  constructor() {
    inject(CarService).getCarDetails().subscribe((response) => this.cars.set(response.data));
  }
}
