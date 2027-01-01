import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ContactMessage } from '../../models/contactMessage';
import { ContactService } from '../../services/contact.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-message-list',
  imports: [DatePipe],
  template: `
    <div class="container section narrow">
      <h1>Mesajlar</h1>
      @for (message of messages(); track message.id) {
        <article class="rental">
          <header>
            <h2 class="h5">{{ message.name }}</h2>
            <span class="muted">{{ message.createdAt | date: 'd MMMM y, HH:mm' }}</span>
          </header>
          <p class="message-text">{{ message.message }}</p>
          <footer>
            <a [href]="'mailto:' + message.email">{{ message.email }}</a>
            <button type="button" class="btn btn-outline-danger btn-sm" (click)="delete(message)">Sil</button>
          </footer>
        </article>
      }
      @if (messages()?.length === 0) {
        <div class="empty"><p>Mesaj yok.</p></div>
      }
    </div>
  `,
})
export class MessageListComponent {
  private readonly contactService = inject(ContactService);
  private readonly toast = inject(ToastService);

  protected readonly messages = signal<ContactMessage[] | null>(null);

  constructor() {
    this.load();
  }

  delete(message: ContactMessage) {
    if (!confirm('Mesaj silinsin mi?')) return;
    this.contactService.delete(message).subscribe((response) => {
      this.toast.success(response.message);
      this.load();
    });
  }

  private load() {
    this.contactService.getAll().subscribe((response) => this.messages.set(response.data));
  }
}
