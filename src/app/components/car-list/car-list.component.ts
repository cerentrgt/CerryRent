import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CarDetail } from '../../models/carDetail';
import { CarService } from '../../services/car.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-car-list',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './car-list.component.html',
})
export class CarListComponent {
  private readonly carService = inject(CarService);
  private readonly toast = inject(ToastService);

  protected readonly cars = signal<CarDetail[]>([]);

  constructor() {
    this.load();
  }

  delete(car: CarDetail) {
    if (!confirm(`${car.brandName} ${car.modelName} silinsin mi?`)) return;
    this.carService.delete(car).subscribe((response) => {
      this.toast.success(response.message);
      this.load();
    });
  }

  private load() {
    this.carService.getCarDetails().subscribe((response) => this.cars.set(response.data));
  }
}
