import { Component, computed, inject, input, linkedSignal, numberAttribute } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ColorService } from '../../services/color.service';
import { ToastService } from '../../services/toast.service';

// Adreste colorId varsa günceller, yoksa yeni kayıt ekler.
@Component({
  selector: 'app-color-form',
  imports: [FormsModule],
  templateUrl: './color-form.component.html',
})
export class ColorFormComponent {
  private readonly colorService = inject(ColorService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  readonly colorId = input(0, { transform: (value: unknown) => numberAttribute(value, 0) });

  private readonly current = computed(() => this.colorService.colors().find((color) => color.colorId === this.colorId()));
  protected readonly name = linkedSignal(() => this.current()?.colorName ?? '');

  save() {
    const color = { colorId: this.colorId(), colorName: this.name().trim() };
    const request = color.colorId ? this.colorService.update(color) : this.colorService.add(color);
    request.subscribe((response) => {
      this.toast.success(response.message);
      this.router.navigate(['/colorlist']);
    });
  }
}
