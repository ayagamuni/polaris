import { Injectable, signal } from '@angular/core';

export type NotificationKind = 'success' | 'error' | 'info';

export interface NotificationMessage {
  id: number;
  kind: NotificationKind;
  title: string;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly nextId = signal(1);
  private readonly items = signal<NotificationMessage[]>([]);

  public readonly messages = this.items.asReadonly();

  public showSuccess(title: string, message: string): void {
    this.push('success', title, message);
  }

  public showError(title: string, message: string): void {
    this.push('error', title, message, 7000);
  }

  public showInfo(title: string, message: string): void {
    this.push('info', title, message);
  }

  public dismiss(id: number): void {
    this.items.update((messages) => messages.filter((message) => message.id !== id));
  }

  private push(kind: NotificationKind, title: string, message: string, timeoutMs = 5000): void {
    const id = this.nextId();
    this.nextId.update((current) => current + 1);
    this.items.update((messages) => [...messages, { id, kind, title, message }]);
    window.setTimeout(() => this.dismiss(id), timeoutMs);
  }
}
