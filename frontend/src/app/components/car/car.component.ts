import { DatePipe } from '@angular/common';
import { Component, computed, effect, inject, input, linkedSignal, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { FUEL_TYPES, SEGMENTS, TRANSMISSIONS } from '../../models/car';
import { CarDetail } from '../../models/carDetail';
import { CarService } from '../../services/car.service';
import { readTrip, Trip } from '../../trip';
import { CarCardComponent } from '../car-card/car-card.component';
import { TripFormComponent } from '../trip-form/trip-form.component';

@Component({
  selector: 'app-car',
  imports: [DatePipe, FormsModule, CarCardComponent, TripFormComponent],
  templateUrl: './car.component.html',
})
export class CarComponent {
  private readonly carService = inject(CarService);
  private readonly router = inject(Router);

  // Adres çubuğundaki parametreler
  readonly pickup = input<string>();
  readonly dropoff = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();
  readonly segment = input<string>();

  protected readonly segments = SEGMENTS;
  protected readonly transmissions = TRANSMISSIONS;
  protected readonly fuelTypes = FUEL_TYPES;

  protected readonly trip = computed(() =>
    readTrip({ pickup: this.pickup(), dropoff: this.dropoff(), from: this.from(), to: this.to() }),
  );
  private readonly cars = signal<CarDetail[] | null>(null);

  protected readonly selectedSegment = linkedSignal(() => this.segment() ?? '');
  protected readonly selectedBrand = signal('');
  protected readonly selectedTransmission = signal('');
  protected readonly selectedFuel = signal('');
  protected readonly sort = signal<'price' | '-price' | '-year'>('price');

  protected readonly brands = computed(() => [...new Set(this.cars()?.map((car) => car.brandName))].sort());

  protected readonly results = computed(() => {
    const sort = this.sort();
    return this.cars()
      ?.filter(
        (car) =>
          (!this.selectedSegment() || car.segment === this.selectedSegment()) &&
          (!this.selectedBrand() || car.brandName === this.selectedBrand()) &&
          (!this.selectedTransmission() || car.transmission === this.selectedTransmission()) &&
          (!this.selectedFuel() || car.fuelType === this.selectedFuel()),
      )
      .sort((a, b) =>
        sort === '-year' ? b.modelYears - a.modelYears : (a.dailyPrice - b.dailyPrice) * (sort === 'price' ? 1 : -1),
      );
  });

  constructor() {
    effect((onCleanup) => {
      const trip = this.trip();
      const request = (
        trip ? this.carService.getAvailable(trip.from, trip.to) : this.carService.getCarDetails()
      ).subscribe((response) => this.cars.set(response.data));
      onCleanup(() => request.unsubscribe());
    });
  }

  search(trip: Trip) {
    this.router.navigate(['/cars'], { queryParams: trip, queryParamsHandling: 'merge' });
  }

  clearFilters() {
    [this.selectedSegment, this.selectedBrand, this.selectedTransmission, this.selectedFuel].forEach((filter) => filter.set(''));
  }
}
