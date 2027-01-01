import { Injectable, signal } from '@angular/core';

export interface Toast {
  id: number;
  type: 'success' | 'info' | 'danger';
  message: string;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private nextId = 0;
  readonly toasts = signal<Toast[]>([]);

  success(message: string) {
    this.show('success', message);
  }

  info(message: string) {
    this.show('info', message);
  }

  error(message: string) {
    this.show('danger', message);
  }

  close(id: number) {
    this.toasts.update((toasts) => toasts.filter((toast) => toast.id !== id));
  }

  private show(type: Toast['type'], message: string) {
    const id = this.nextId++;
    this.toasts.update((toasts) => [...toasts, { id, type, message: message.trim() }]);
    setTimeout(() => this.close(id), 5000);
  }
}
