import { CurrencyPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CarDetail } from '../../models/carDetail';
import { Trip, tripDays } from '../../trip';
import { CarImageComponent } from '../car-image/car-image.component';

@Component({
  selector: 'app-car-card',
  imports: [CurrencyPipe, RouterLink, CarImageComponent],
  template: `
    <a class="car-card" [routerLink]="['/cars', car().id]" [queryParams]="trip()">
      <app-car-image [car]="car()" />
      <div class="car-card-body">
        <span class="segment">{{ car().segment }}</span>
        <h3>{{ car().brandName }} {{ car().modelName }}</h3>
        <ul class="specs">
          <li>{{ car().transmission }}</li>
          <li>{{ car().fuelType }}</li>
          <li>{{ car().seats }} kişi</li>
          <li>{{ car().luggage }} bavul</li>
        </ul>
        <div class="car-card-price">
          <span><strong>{{ car().dailyPrice | currency: 'TRY' : 'symbol-narrow' : '1.0-2' }}</strong> / gün</span>
          @if (days(); as days) {
            <span>{{ days }} gün {{ days * car().dailyPrice | currency: 'TRY' : 'symbol-narrow' : '1.0-2' }}</span>
          }
        </div>
      </div>
    </a>
  `,
})
export class CarCardComponent {
  readonly car = input.required<CarDetail>();
  readonly trip = input<Trip | null>(null);
  protected readonly days = computed(() => (this.trip() ? tripDays(this.trip()!.from, this.trip()!.to) : 0));
}
