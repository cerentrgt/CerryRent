import { Component, computed, input } from '@angular/core';
import { CarDetail } from '../../models/carDetail';

interface Shape {
  body: string;
  windows: string;
  wheels: number[];
}

const HATCHBACK: Shape = {
  body: 'M20 112V94Q22 82 40 78L92 70 128 42Q134 37 144 37H236Q250 37 258 50L272 76Q284 82 284 96V112Z',
  windows: 'M106 70 134 47Q137 45 142 45H180V70ZM188 45H234Q243 45 247 53L256 70H188Z',
  wheels: [74, 232],
};
const SEDAN: Shape = {
  body: 'M16 112V96Q18 84 38 80L92 72 128 46Q134 41 144 41H208Q218 41 226 47L256 70 296 76Q304 78 304 90V112Z',
  windows: 'M106 72 134 51Q137 49 142 49H172V72ZM180 49H208Q214 49 220 54L242 72H180Z',
  wheels: [72, 250],
};
const SUV: Shape = {
  body: 'M18 112V84Q20 72 38 69L88 62 120 32Q126 27 136 27H256Q268 27 274 38L290 66Q298 72 298 84V112Z',
  windows: 'M102 62 127 38Q130 35 136 35H176V62ZM184 35H228V62H184ZM236 35H254Q262 35 266 42L276 62H236Z',
  wheels: [76, 242],
};

const PAINT: Record<string, string> = {
  Beyaz: '#f7f9fa',
  Siyah: '#2b323b',
  Gri: '#8d98a3',
  Kırmızı: '#c4372f',
  Mavi: '#2f68b5',
  Sarı: '#e8c420',
};

// Aracın resmi yüklenmemişse sınıfına ve rengine uygun bir çizim gösterir.
@Component({
  selector: 'app-car-image',
  template: `
    @if (car().imagePath; as path) {
      <img [src]="'/uploads/' + path" [alt]="label()" loading="lazy" />
    } @else {
      <svg viewBox="0 0 320 150" role="img" [attr.aria-label]="label() + ' (temsili çizim)'">
        <path d="M0 134H320" class="road" />
        <path [attr.d]="shape().body" [attr.fill]="paint()" class="body" />
        <path [attr.d]="shape().windows" class="glass" />
        @for (x of shape().wheels; track x) {
          <circle [attr.cx]="x" cy="112" r="22" class="tyre" />
          <circle [attr.cx]="x" cy="112" r="10" class="rim" />
        }
      </svg>
    }
  `,
  styles: `
    :host { display: block; aspect-ratio: 16 / 9; background: #ecebf8; overflow: hidden; }
    img { width: 100%; height: 100%; object-fit: cover; display: block; }
    svg { width: 100%; height: 100%; padding: 6% 9%; display: block; }
    .road { stroke: #b6c0c9; stroke-width: 2; }
    .body { stroke: #23244f; stroke-opacity: 0.35; stroke-width: 1.5; }
    .glass { fill: #23244f; fill-opacity: 0.78; }
    .tyre { fill: #23244f; }
    .rim { fill: #c9d1d8; }
  `,
})
export class CarImageComponent {
  readonly car = input.required<CarDetail>();

  protected readonly label = computed(() => `${this.car().brandName} ${this.car().modelName}`);
  protected readonly paint = computed(() => PAINT[this.car().colorName] ?? '#6c8f8a');
  protected readonly shape = computed(() => {
    const segment = this.car().segment;
    return segment === 'SUV' ? SUV : segment === 'Ekonomik' ? HATCHBACK : SEDAN;
  });
}
