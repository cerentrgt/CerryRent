import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { lastValueFrom } from 'rxjs';
import { FUEL_TYPES, SEGMENTS, TRANSMISSIONS } from '../../models/car';
import { CarImage } from '../../models/carImage';
import { BrandService } from '../../services/brand.service';
import { CarService } from '../../services/car.service';
import { ColorService } from '../../services/color.service';
import { ToastService } from '../../services/toast.service';
import { prepareImage } from '../../prepare-image';

// Adreste carId varsa günceller, yoksa yeni araç ekler.
@Component({
  selector: 'app-car-form',
  imports: [ReactiveFormsModule],
  templateUrl: './car-form.component.html',
})
export class CarFormComponent implements OnInit {
  private readonly carService = inject(CarService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  protected readonly brands = inject(BrandService).brands;
  protected readonly colors = inject(ColorService).colors;
  protected readonly segments = SEGMENTS;
  protected readonly transmissions = TRANSMISSIONS;
  protected readonly fuelTypes = FUEL_TYPES;
  protected readonly images = signal<CarImage[]>([]);
  protected readonly uploading = signal(false);

  readonly carId = input(0, { transform: (value: unknown) => numberAttribute(value, 0) });

  protected readonly form = inject(NonNullableFormBuilder).group({
    brandId: [0, Validators.min(1)],
    modelName: ['', [Validators.required, Validators.maxLength(50)]],
    colorId: [0, Validators.min(1)],
    descriptions: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    modelYears: [new Date().getFullYear(), [Validators.required, Validators.min(1901)]],
    dailyPrice: [1000, [Validators.required, Validators.min(1)]],
    segment: [SEGMENTS[0], Validators.required],
    transmission: [TRANSMISSIONS[0], Validators.required],
    fuelType: [FUEL_TYPES[0], Validators.required],
    seats: [5, [Validators.required, Validators.min(1), Validators.max(9)]],
    luggage: [2, [Validators.required, Validators.min(0), Validators.max(10)]],
    deposit: [5000, [Validators.required, Validators.min(0)]],
    dailyKmLimit: [300, [Validators.required, Validators.min(1)]],
    minDriverAge: [21, [Validators.required, Validators.min(18), Validators.max(99)]],
    minLicenseYears: [1, [Validators.required, Validators.min(0), Validators.max(50)]],
  });

  ngOnInit() {
    if (!this.carId()) return;
    this.loadImages();
    this.carService.getCarById(this.carId()).subscribe(({ data }) => {
      if (data) {
        this.form.patchValue(data);
      } else {
        this.toast.error('Araç bulunamadı.');
        this.router.navigate(['/carlist']);
      }
    });
  }

  save() {
    const car = { id: this.carId(), ...this.form.getRawValue() };
    if (car.id) {
      this.carService.update(car).subscribe((response) => {
        this.toast.success(response.message);
        this.router.navigate(['/carlist']);
      });
    } else {
      // Resim, kayıtlı bir araca bağlandığı için ekledikten sonra düzenleme sayfasına geçilir.
      this.carService.add(car).subscribe((response) => {
        this.toast.success(`${response.message.trim()}. Şimdi resim ekleyebilirsiniz.`);
        this.router.navigate(['/cars/update', response.data]);
      });
    }
  }

  async upload(event: Event) {
    const input = event.target as HTMLInputElement;
    const files = [...(input.files ?? [])];
    // Aynı dosya yeniden seçilebilsin.
    input.value = '';

    this.uploading.set(true);
    for (const file of files) {
      let image: File;
      try {
        image = await prepareImage(file);
      } catch {
        this.toast.error(`${file.name} açılamadı. JPEG, PNG veya WebP bir resim seçin.`);
        continue;
      }
      // Hata olursa bildirimi errorInterceptor gösterir ve null döner.
      const response = await lastValueFrom(this.carService.addImage(this.carId(), image), { defaultValue: null });
      if (response) this.toast.success(response.message);
    }
    this.uploading.set(false);
    this.loadImages();
  }

  deleteImage(image: CarImage) {
    if (!confirm('Resim silinsin mi?')) return;
    this.carService.deleteImage(image).subscribe((response) => {
      this.toast.success(response.message);
      this.loadImages();
    });
  }

  private loadImages() {
    this.carService.getImages(this.carId()).subscribe((response) => this.images.set(response.data));
  }
}
