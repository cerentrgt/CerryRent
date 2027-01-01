import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { User } from '../../models/user';
import { ToastService } from '../../services/toast.service';
import { UserService } from '../../services/user.service';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule],
  templateUrl: './profile.component.html',
})
export class ProfileComponent {
  private readonly userService = inject(UserService);
  private readonly toast = inject(ToastService);
  private readonly builder = inject(NonNullableFormBuilder);
  private readonly user = signal<User | null>(null);

  protected readonly info = this.builder.group({
    firstName: ['', [Validators.required, Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
  });
  protected readonly password = this.builder.group({
    oldPassword: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
  });

  constructor() {
    this.userService.getMe().subscribe(({ data }) => {
      this.user.set(data);
      this.info.patchValue(data);
    });
  }

  saveInfo() {
    this.userService
      .update({ id: this.user()!.id, ...this.info.getRawValue() })
      .subscribe((response) => this.toast.success(response.message));
  }

  savePassword() {
    const { oldPassword, newPassword } = this.password.getRawValue();
    this.userService.changePassword(oldPassword, newPassword).subscribe((response) => {
      this.toast.success(response.message);
      this.password.reset();
    });
  }
}
