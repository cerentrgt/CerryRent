import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Brand } from '../../models/brand';
import { BrandService } from '../../services/brand.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-brand-list',
  imports: [RouterLink],
  templateUrl: './brand-list.component.html',
})
export class BrandListComponent {
  private readonly brandService = inject(BrandService);
  private readonly toast = inject(ToastService);

  protected readonly brands = this.brandService.brands;

  delete(brand: Brand) {
    if (!confirm(`${brand.brandName} silinsin mi?`)) return;
    this.brandService.delete(brand).subscribe((response) => this.toast.success(response.message));
  }
}
