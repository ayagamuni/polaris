import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { AuthSessionService } from './core/auth-session.service';
import { NotificationService } from './core/notification.service';

describe('App', () => {
  const initialize = vi.fn<() => Promise<void>>();
  const dismiss = vi.fn<(id: number) => void>();

  beforeEach(async () => {
    initialize.mockReset();
    initialize.mockResolvedValue();
    dismiss.mockReset();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]),
        {
          provide: AuthSessionService,
          useValue: {
            initialize,
          },
        },
        {
          provide: NotificationService,
          useValue: {
            messages: signal([]),
            dismiss,
          },
        },
      ],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
    expect(initialize).toHaveBeenCalledOnce();
  });

  it('should render the application shell', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.app-shell')).not.toBeNull();
    expect(compiled.querySelector('.toast-stack')).not.toBeNull();
  });
});
