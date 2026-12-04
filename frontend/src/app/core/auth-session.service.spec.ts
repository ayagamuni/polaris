import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL, type CurrentUserResponse, type LoginResponse } from './models';
import { NotificationService } from './notification.service';
import { AuthSessionService } from './auth-session.service';

describe('AuthSessionService', () => {
  let httpTesting: HttpTestingController;
  let notifications: NotificationService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.resetTestingModule();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), NotificationService],
    });

    httpTesting = TestBed.inject(HttpTestingController);
    notifications = TestBed.inject(NotificationService);
  });

  afterEach(() => {
    httpTesting.verify();
    localStorage.clear();
  });

  it('stores the login token, active role, and current profile after login', async () => {
    const service = TestBed.inject(AuthSessionService);
    const loginPromise = service.login({ userName: 'initiator', password: 'Password123!' });

    const loginRequest = httpTesting.expectOne(`${API_BASE_URL}/auth/login`);
    expect(loginRequest.request.method).toBe('POST');
    loginRequest.flush(createLoginResponse());

    await Promise.resolve();

    const meRequest = httpTesting.expectOne(`${API_BASE_URL}/auth/me`);
    expect(meRequest.request.method).toBe('GET');
    expect(meRequest.request.headers.get('Authorization')).toBe('Bearer token-123');
    meRequest.flush(createCurrentUserResponse());

    await loginPromise;

    expect(service.isAuthenticated()).toBe(true);
    expect(service.activeRole()).toBe('Initiator');
    expect(service.profile()?.displayName).toBe('Initiator User');
    expect(service.getAuthorizationHeader()).toBe('Bearer token-123');
    expect(localStorage.getItem('polaris-car-session')).toContain('token-123');
  });

  it('hydrates the current user from stored session data during initialize', async () => {
    localStorage.setItem('polaris-car-session', JSON.stringify({
      accessToken: 'saved-token',
      expiresAtUtc: '2099-01-01T00:00:00Z',
      activeRole: 'Owner',
      availableContexts: ['Initiator', 'Owner'],
      profile: null,
    }));

    const service = TestBed.inject(AuthSessionService);
    const initializePromise = service.initialize();

    const meRequest = httpTesting.expectOne(`${API_BASE_URL}/auth/me`);
    expect(meRequest.request.headers.get('Authorization')).toBe('Bearer saved-token');
    meRequest.flush({
      ...createCurrentUserResponse(),
      activeRole: 'Owner',
      availableContexts: ['Initiator', 'Owner'],
      assignedRoles: ['Initiator', 'Owner'],
    } satisfies CurrentUserResponse);

    await initializePromise;

    expect(service.isAuthenticated()).toBe(true);
    expect(service.activeRole()).toBe('Owner');
    expect(service.profile()?.activeRole).toBe('Owner');
  });

  it('clears the session and shows an error when initialize detects an expired session', async () => {
    const showErrorSpy = vi.spyOn(notifications, 'showError');

    localStorage.setItem('polaris-car-session', JSON.stringify({
      accessToken: 'expired-token',
      expiresAtUtc: '2099-01-01T00:00:00Z',
      activeRole: 'Approver',
      availableContexts: ['Initiator', 'Owner', 'Approver'],
      profile: null,
    }));

    const service = TestBed.inject(AuthSessionService);
    const initializePromise = service.initialize();

    const meRequest = httpTesting.expectOne(`${API_BASE_URL}/auth/me`);
    meRequest.flush({ detail: 'Session is no longer valid.' }, { status: 401, statusText: 'Unauthorized' });

    await initializePromise;

    expect(service.isAuthenticated()).toBe(false);
    expect(service.profile()).toBeNull();
    expect(localStorage.getItem('polaris-car-session')).toBeNull();
    expect(showErrorSpy).toHaveBeenCalledOnce();
  });

  it('removes the stored session on logout', () => {
    localStorage.setItem('polaris-car-session', JSON.stringify({
      accessToken: 'logout-token',
      expiresAtUtc: '2099-01-01T00:00:00Z',
      activeRole: 'Initiator',
      availableContexts: ['Initiator'],
      profile: createCurrentUserResponse(),
    }));

    const service = TestBed.inject(AuthSessionService);
    service.logout();

    expect(service.isAuthenticated()).toBe(false);
    expect(service.getAuthorizationHeader()).toBeNull();
    expect(localStorage.getItem('polaris-car-session')).toBeNull();
  });
});

function createLoginResponse(): LoginResponse {
  return {
    accessToken: 'token-123',
    expiresAtUtc: '2099-01-01T00:00:00Z',
    userId: 'user-1',
    displayName: 'Initiator User',
    activeRole: 'Initiator',
    availableContexts: ['Initiator'],
  };
}

function createCurrentUserResponse(): CurrentUserResponse {
  return {
    userId: 'user-1',
    userName: 'initiator',
    displayName: 'Initiator User',
    email: 'initiator@example.com',
    activeRole: 'Initiator',
    assignedRoles: ['Initiator'],
    availableContexts: ['Initiator'],
  };
}
