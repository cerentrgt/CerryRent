import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RentalDetail } from '../../models/rental';
import { RentalService } from '../../services/rental.service';
import { ToastService } from '../../services/toast.service';
import { RENTAL_STATUS } from '../rental-list/rental-status';

@Component({
  selector: 'app-my-rentals',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './my-rentals.component.html',
})
export class MyRentalsComponent {
  private readonly rentalService = inject(RentalService);
  private readonly toast = inject(ToastService);

  // Yeni tamamlanan rezervasyonun numarası.
  readonly code = input<string>();

  protected readonly status = RENTAL_STATUS;
  protected readonly rentals = signal<RentalDetail[] | null>(null);

  constructor() {
    this.load();
  }

  cancel(rental: RentalDetail) {
    if (!confirm(`${rental.code} numaralı rezervasyon iptal edilsin mi?`)) return;
    this.rentalService.cancel(rental.id).subscribe((response) => {
      this.toast.success(response.message);
      this.load();
    });
  }

  private load() {
    this.rentalService.getMine().subscribe((response) => this.rentals.set(response.data));
  }
}
