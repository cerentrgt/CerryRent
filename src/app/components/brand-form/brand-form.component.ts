import { Component, computed, inject, input, linkedSignal, numberAttribute } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { BrandService } from '../../services/brand.service';
import { ToastService } from '../../services/toast.service';

// Adreste brandId varsa günceller, yoksa yeni kayıt ekler.
@Component({
  selector: 'app-brand-form',
  imports: [FormsModule],
  templateUrl: './brand-form.component.html',
})
export class BrandFormComponent {
  private readonly brandService = inject(BrandService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  readonly brandId = input(0, { transform: (value: unknown) => numberAttribute(value, 0) });

  private readonly current = computed(() => this.brandService.brands().find((brand) => brand.brandId === this.brandId()));
  protected readonly name = linkedSignal(() => this.current()?.brandName ?? '');

  save() {
    const brand = { brandId: this.brandId(), brandName: this.name().trim() };
    const request = brand.brandId ? this.brandService.update(brand) : this.brandService.add(brand);
    request.subscribe((response) => {
      this.toast.success(response.message);
      this.router.navigate(['/brandlist']);
    });
  }
}
