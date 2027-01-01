import { CurrencyPipe } from '@angular/common';
import { Component, computed, effect, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CarDetail } from '../../models/carDetail';
import { CarImage } from '../../models/carImage';
import { Quote } from '../../models/rental';
import { CarService } from '../../services/car.service';
import { RentalService } from '../../services/rental.service';
import { readTrip, Trip } from '../../trip';
import { CarImageComponent } from '../car-image/car-image.component';
import { TripFormComponent } from '../trip-form/trip-form.component';

@Component({
  selector: 'app-car-detail',
  imports: [CurrencyPipe, RouterLink, CarImageComponent, TripFormComponent],
  templateUrl: './car-detail.component.html',
})
export class CarDetailComponent implements OnInit {
  private readonly carService = inject(CarService);
  private readonly rentalService = inject(RentalService);
  private readonly router = inject(Router);

  readonly carId = input.required({ transform: numberAttribute });
  readonly pickup = input<string>();
  readonly dropoff = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();

  protected readonly trip = computed(() =>
    readTrip({ pickup: this.pickup(), dropoff: this.dropoff(), from: this.from(), to: this.to() }),
  );
  protected readonly car = signal<CarDetail | undefined>(undefined);
  protected readonly images = signal<CarImage[]>([]);
  protected readonly selectedImage = signal<string | null>(null);
  protected readonly loaded = signal(false);
  protected readonly quote = signal<Quote | null>(null);

  // Küçük resimlerden birine basılınca büyük görselde o gösterilir.
  protected readonly shown = computed(() => {
    const car = this.car();
    return car && { ...car, imagePath: this.selectedImage() ?? car.imagePath };
  });

  constructor() {
    effect((onCleanup) => {
      const trip = this.trip();
      this.quote.set(null);
      if (!trip) return;
      const request = this.rentalService
        .quote({
          carId: this.carId(),
          pickupOfficeId: trip.pickup,
          returnOfficeId: trip.dropoff,
          rentDate: trip.from,
          returnDate: trip.to,
          extras: [],
        })
        .subscribe((response) => this.quote.set(response.data));
      onCleanup(() => request.unsubscribe());
    });
  }

  ngOnInit() {
    this.carService.getCarDetailById(this.carId()).subscribe((response) => {
      this.car.set(response.data[0]);
      this.loaded.set(true);
    });
    this.carService.getImages(this.carId()).subscribe((response) => this.images.set(response.data));
  }

  search(trip: Trip) {
    this.router.navigate([], { queryParams: trip });
  }
}
