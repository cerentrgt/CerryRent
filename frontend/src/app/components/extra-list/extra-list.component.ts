import { CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Extra } from '../../models/extra';
import { ExtraService } from '../../services/extra.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-extra-list',
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './extra-list.component.html',
})
export class ExtraListComponent {
  private readonly service = inject(ExtraService);
  private readonly toast = inject(ToastService);

  protected readonly items = this.service.items;
  // Düzenlenen kaydın numarası, 0 ise yeni kayıt eklenir.
  protected readonly editingId = signal(0);
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(50)]],
    description: ['', Validators.maxLength(200)],
    price: [100, [Validators.required, Validators.min(1)]],
    isPerDay: [true],
    maxQuantity: [1, [Validators.required, Validators.min(1), Validators.max(10)]],
  });

  edit(item: Extra) {
    this.editingId.set(item.id);
    this.form.reset({ ...item, description: item.description ?? '' });
  }

  clear() {
    this.editingId.set(0);
    this.form.reset();
  }

  save() {
    const item = { id: this.editingId(), ...this.form.getRawValue() };
    (item.id ? this.service.update(item) : this.service.add(item)).subscribe((response) => {
      this.toast.success(response.message);
      this.clear();
    });
  }

  delete(item: Extra) {
    if (!confirm(`${item.name} silinsin mi?`)) return;
    this.service.delete(item).subscribe((response) => {
      this.toast.success(response.message);
      if (this.editingId() === item.id) this.clear();
    });
  }
}
