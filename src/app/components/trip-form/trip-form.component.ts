import { Component, computed, effect, inject, input, linkedSignal, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OfficeService } from '../../services/office.service';
import { dateAfter, Trip, tripDays } from '../../trip';

const TIMES = Array.from({ length: 48 }, (_, i) => `${String(Math.floor(i / 2)).padStart(2, '0')}:${i % 2 ? '30' : '00'}`);

@Component({
  selector: 'app-trip-form',
  imports: [FormsModule],
  templateUrl: './trip-form.component.html',
})
export class TripFormComponent {
  protected readonly offices = inject(OfficeService).items;
  protected readonly times = TIMES;
  protected readonly today = dateAfter(0);

  readonly trip = input<Trip | null>(null);
  readonly submitLabel = input('Araç Bul');
  // Dar alanlarda alanlar alt alta dizilir.
  readonly stacked = input(false);
  readonly search = output<Trip>();

  protected readonly pickup = linkedSignal(() => this.trip()?.pickup ?? this.offices()[0]?.id ?? 0);
  protected readonly dropoff = linkedSignal(() => this.trip()?.dropoff ?? this.pickup());
  protected readonly otherOffice = linkedSignal(() => !!this.trip() && this.trip()!.dropoff !== this.trip()!.pickup);
  protected readonly fromDate = linkedSignal(() => this.trip()?.from.slice(0, 10) ?? dateAfter(1));
  protected readonly fromTime = linkedSignal(() => this.trip()?.from.slice(11) ?? '10:00');
  protected readonly toDate = linkedSignal(() => this.trip()?.to.slice(0, 10) ?? dateAfter(4));
  protected readonly toTime = linkedSignal(() => this.trip()?.to.slice(11) ?? '10:00');
  protected readonly error = signal('');

  protected readonly days = computed(() => tripDays(this.from(), this.to()));

  constructor() {
    // Alış ileri alınırsa iade geride kalmasın.
    effect(() => {
      const from = this.fromDate();
      if (from && this.toDate() < from) this.toDate.set(dateAfter(1, new Date(from + 'T00:00')));
    });
  }

  submit() {
    this.error.set(this.validate());
    if (this.error()) return;
    const dropoff = this.otherOffice() ? this.dropoff() : this.pickup();
    this.search.emit({ pickup: this.pickup(), dropoff, from: this.from(), to: this.to() });
  }

  private validate(): string {
    if (!this.pickup()) return 'Alış ofisini seçin.';
    if (!this.fromDate() || !this.toDate()) return 'Alış ve iade tarihini seçin.';
    if (new Date(this.from()) < new Date()) return 'Alış zamanı geçmişte olamaz.';
    if (!this.days()) return 'İade, alış zamanından sonra olmalı.';
    if (this.days() > 90) return 'En fazla 90 günlük kiralama yapılabilir.';
    return '';
  }

  private from() {
    return `${this.fromDate()}T${this.fromTime()}`;
  }

  private to() {
    return `${this.toDate()}T${this.toTime()}`;
  }
}
