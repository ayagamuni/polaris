import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthSessionService } from './core/auth-session.service';
import { NotificationService } from './core/notification.service';

@Component({
  imports: [CommonModule, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  template: `
    <div class="app-shell">
      <router-outlet />

      <div class="toast-stack" aria-live="polite" aria-atomic="true">
        @for (message of notifications.messages(); track message.id) {
          <section class="toast" [class.toast--error]="message.kind === 'error'" [class.toast--success]="message.kind === 'success'">
            <div>
              <strong>{{ message.title }}</strong>
              <p>{{ message.message }}</p>
            </div>
            <button type="button" class="toast__dismiss" (click)="notifications.dismiss(message.id)" aria-label="Dismiss notification">×</button>
          </section>
        }
      </div>
    </div>
  `,
})
export class App {
  protected readonly notifications = inject(NotificationService);
  private readonly authSession = inject(AuthSessionService);

  public constructor() {
    void this.authSession.initialize();
  }
}
