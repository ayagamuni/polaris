import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { getApiErrorMessage } from './api-error';
import {
  API_BASE_URL,
  type ApplicationRole,
  type CurrentUserResponse,
  type LoginRequest,
  type LoginResponse,
  type SwitchRoleRequest,
} from './models';
import { NotificationService } from './notification.service';

interface StoredSession {
  accessToken: string;
  expiresAtUtc: string;
  activeRole: ApplicationRole;
  availableContexts: ApplicationRole[];
  profile: CurrentUserResponse | null;
}

@Injectable({ providedIn: 'root' })
export class AuthSessionService {
  private static readonly storageKey = 'polaris-car-session';

  private readonly http = inject(HttpClient);
  private readonly notifications = inject(NotificationService);

  private readonly session = signal<StoredSession | null>(this.readStoredSession());
  private readonly initializing = signal(false);

  public readonly token = computed(() => this.session()?.accessToken ?? null);
  public readonly profile = computed(() => this.session()?.profile ?? null);
  public readonly activeRole = computed(() => this.session()?.activeRole ?? null);
  public readonly availableContexts = computed(() => this.session()?.availableContexts ?? []);
  public readonly isAuthenticated = computed(() => this.hasValidToken(this.session()));
  public readonly isInitializing = this.initializing.asReadonly();

  public async initialize(): Promise<void> {
    const session = this.session();
    if (!session || !this.hasValidToken(session)) {
      this.clearSession();
      return;
    }

    if (session.profile) {
      return;
    }

    this.initializing.set(true);
    try {
      const profile = await this.fetchCurrentUser();
      this.persistSession({ ...session, profile, activeRole: profile.activeRole, availableContexts: profile.availableContexts });
    } catch (error) {
      this.clearSession();
      this.notifications.showError('Session expired', getApiErrorMessage(error, 'Please sign in again.'));
    } finally {
      this.initializing.set(false);
    }
  }

  public async login(request: LoginRequest): Promise<void> {
    const response = await firstValueFrom(this.http.post<LoginResponse>(`${API_BASE_URL}/auth/login`, request));
    const profile = await firstValueFrom(this.http.get<CurrentUserResponse>(`${API_BASE_URL}/auth/me`, {
      headers: { Authorization: `Bearer ${response.accessToken}` },
    }));

    this.persistSession({
      accessToken: response.accessToken,
      expiresAtUtc: response.expiresAtUtc,
      activeRole: response.activeRole,
      availableContexts: response.availableContexts,
      profile,
    });
  }

  public async switchRole(requestedRole: ApplicationRole): Promise<void> {
    const request: SwitchRoleRequest = { requestedRole };
    const response = await firstValueFrom(this.http.post<LoginResponse>(`${API_BASE_URL}/auth/switch-role`, request));
    const profile = await this.fetchCurrentUser(response.accessToken);

    this.persistSession({
      accessToken: response.accessToken,
      expiresAtUtc: response.expiresAtUtc,
      activeRole: response.activeRole,
      availableContexts: response.availableContexts,
      profile,
    });
  }

  public logout(): void {
    this.clearSession();
  }

  public getAuthorizationHeader(): string | null {
    const token = this.token();
    return token ? `Bearer ${token}` : null;
  }

  private async fetchCurrentUser(token?: string): Promise<CurrentUserResponse> {
    const authorization = token ?? this.token();
    return firstValueFrom(this.http.get<CurrentUserResponse>(`${API_BASE_URL}/auth/me`, {
      headers: authorization ? { Authorization: `Bearer ${authorization}`.replace('Bearer Bearer ', 'Bearer ') } : undefined,
    }));
  }

  private hasValidToken(session: StoredSession | null): boolean {
    return !!session?.accessToken && new Date(session.expiresAtUtc).getTime() > Date.now();
  }

  private persistSession(session: StoredSession): void {
    this.session.set(session);
    localStorage.setItem(AuthSessionService.storageKey, JSON.stringify(session));
  }

  private clearSession(): void {
    this.session.set(null);
    localStorage.removeItem(AuthSessionService.storageKey);
  }

  private readStoredSession(): StoredSession | null {
    const raw = localStorage.getItem(AuthSessionService.storageKey);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as StoredSession;
    } catch {
      localStorage.removeItem(AuthSessionService.storageKey);
      return null;
    }
  }
}
