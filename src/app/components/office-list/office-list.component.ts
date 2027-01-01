import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Office } from '../../models/office';
import { OfficeService } from '../../services/office.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-office-list',
  imports: [ReactiveFormsModule],
  templateUrl: './office-list.component.html',
})
export class OfficeListComponent {
  private readonly service = inject(OfficeService);
  private readonly toast = inject(ToastService);

  protected readonly items = this.service.items;
  // Düzenlenen kaydın numarası, 0 ise yeni kayıt eklenir.
  protected readonly editingId = signal(0);
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    city: ['', [Validators.required, Validators.maxLength(50)]],
    address: ['', [Validators.required, Validators.maxLength(250)]],
    phone: ['', Validators.maxLength(20)],
    workingHours: ['', [Validators.required, Validators.maxLength(100)]],
  });

  edit(item: Office) {
    this.editingId.set(item.id);
    this.form.reset({ ...item, phone: item.phone ?? '' });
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

  delete(item: Office) {
    if (!confirm(`${item.name} silinsin mi?`)) return;
    this.service.delete(item).subscribe((response) => {
      this.toast.success(response.message);
      if (this.editingId() === item.id) this.clear();
    });
  }
}
