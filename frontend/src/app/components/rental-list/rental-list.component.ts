import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RentalDetail } from '../../models/rental';
import { ResponseModel } from '../../models/responseModel';
import { RentalService } from '../../services/rental.service';
import { ToastService } from '../../services/toast.service';
import { Observable } from 'rxjs';
import { RENTAL_STATUS } from './rental-status';

@Component({
  selector: 'app-rental-list',
  imports: [CurrencyPipe, DatePipe, FormsModule],
  templateUrl: './rental-list.component.html',
})
export class RentalListComponent {
  private readonly rentalService = inject(RentalService);
  private readonly toast = inject(ToastService);
  private readonly rentals = signal<RentalDetail[]>([]);

  protected readonly status = RENTAL_STATUS;
  protected readonly text = signal('');
  protected readonly selectedStatus = signal('Active');

  protected readonly results = computed(() => {
    const text = this.text().trim().toLocaleLowerCase('tr');
    return this.rentals().filter(
      (rental) =>
        (!this.selectedStatus() || rental.status === this.selectedStatus()) &&
        `${rental.code} ${rental.driverName} ${rental.driverPhone} ${rental.email}`.toLocaleLowerCase('tr').includes(text),
    );
  });

  constructor() {
    this.load();
  }

  started(rental: RentalDetail) {
    return new Date(rental.rentDate) <= new Date();
  }

  complete(rental: RentalDetail) {
    if (confirm(`${rental.code}: araç geri teslim alındı mı?`)) this.run(this.rentalService.complete(rental.id));
  }

  cancel(rental: RentalDetail) {
    if (confirm(`${rental.code} iptal edilsin mi?`)) this.run(this.rentalService.cancel(rental.id));
  }

  private run(request: Observable<ResponseModel>) {
    request.subscribe((response) => {
      this.toast.success(response.message);
      this.load();
    });
  }

  private load() {
    this.rentalService.getAll().subscribe((response) => this.rentals.set(response.data));
  }
}
