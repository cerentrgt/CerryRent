import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, effect, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { CarDetail } from '../../models/carDetail';
import { Extra } from '../../models/extra';
import { Quote, QuoteRequest } from '../../models/rental';
import { AuthService } from '../../services/auth.service';
import { CarService } from '../../services/car.service';
import { ExtraService } from '../../services/extra.service';
import { OfficeService } from '../../services/office.service';
import { RentalService } from '../../services/rental.service';
import { dateAfter, readTrip } from '../../trip';
import { CarImageComponent } from '../car-image/car-image.component';

@Component({
  selector: 'app-booking',
  imports: [CurrencyPipe, DatePipe, ReactiveFormsModule, RouterLink, CarImageComponent],
  templateUrl: './booking.component.html',
})
export class BookingComponent implements OnInit {
  private readonly carService = inject(CarService);
  private readonly rentalService = inject(RentalService);
  private readonly router = inject(Router);
  private readonly offices = inject(OfficeService).items;

  readonly carId = input.required({ transform: numberAttribute });
  readonly pickup = input<string>();
  readonly dropoff = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();

  protected readonly today = dateAfter(0);
  protected readonly extras = inject(ExtraService).items;
  protected readonly quantities = signal<Record<number, number>>({});
  protected readonly car = signal<CarDetail | undefined>(undefined);
  protected readonly quote = signal<Quote | null>(null);
  protected readonly saving = signal(false);

  protected readonly trip = computed(() =>
    readTrip({ pickup: this.pickup(), dropoff: this.dropoff(), from: this.from(), to: this.to() }),
  );
  protected readonly pickupOffice = computed(() => this.offices().find((office) => office.id === this.trip()?.pickup));
  protected readonly returnOffice = computed(() => this.offices().find((office) => office.id === this.trip()?.dropoff));

  private readonly request = computed<QuoteRequest | null>(() => {
    const trip = this.trip();
    return (
      trip && {
        carId: this.carId(),
        pickupOfficeId: trip.pickup,
        returnOfficeId: trip.dropoff,
        rentDate: trip.from,
        returnDate: trip.to,
        extras: Object.entries(this.quantities())
          .filter(([, quantity]) => quantity > 0)
          .map(([extraId, quantity]) => ({ extraId: Number(extraId), quantity })),
      }
    );
  });

  protected readonly form = inject(NonNullableFormBuilder).group({
    driverName: [inject(AuthService).userName(), [Validators.required, Validators.maxLength(100)]],
    driverPhone: ['', [Validators.required, Validators.pattern(/^\+?[0-9 ()]{10,20}$/)]],
    driverBirthDate: ['', Validators.required],
    driverLicenseDate: ['', Validators.required],
    companyName: ['', Validators.maxLength(100)],
    accepted: [false, Validators.requiredTrue],
  });

  constructor() {
    effect((onCleanup) => {
      const request = this.request();
      if (!request) return;
      const subscription = this.rentalService.quote(request).subscribe((response) => this.quote.set(response.data));
      onCleanup(() => subscription.unsubscribe());
    });
  }

  ngOnInit() {
    if (!this.trip()) {
      this.router.navigate(['/cars', this.carId()], { replaceUrl: true });
      return;
    }
    this.carService.getCarDetailById(this.carId()).subscribe((response) => this.car.set(response.data[0]));
  }

  change(extra: Extra, step: number) {
    this.quantities.update((quantities) => ({
      ...quantities,
      [extra.id]: Math.min(extra.maxQuantity, Math.max(0, (quantities[extra.id] ?? 0) + step)),
    }));
  }

  reserve() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { accepted, ...driver } = this.form.getRawValue();
    this.saving.set(true);
    this.rentalService
      .reserve({ ...this.request()!, ...driver })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe((response) => this.router.navigate(['/my-rentals'], { queryParams: { code: response.data } }));
  }

  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    return control.touched && control.invalid;
  }
}
