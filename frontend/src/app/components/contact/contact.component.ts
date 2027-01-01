import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ContactService } from '../../services/contact.service';
import { OfficeService } from '../../services/office.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-contact',
  imports: [ReactiveFormsModule],
  templateUrl: './contact.component.html',
})
export class ContactComponent {
  private readonly contactService = inject(ContactService);
  private readonly toast = inject(ToastService);

  protected readonly offices = inject(OfficeService).items;
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    message: ['', [Validators.required, Validators.maxLength(2000)]],
  });

  send() {
    this.contactService.send(this.form.getRawValue()).subscribe((response) => {
      this.toast.success(response.message);
      this.form.reset();
    });
  }
}
