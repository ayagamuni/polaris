import { HttpRequest, HttpResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { lastValueFrom, of } from 'rxjs';
import { AuthSessionService } from './auth-session.service';
import { authInterceptor } from './auth.interceptor';

describe('authInterceptor', () => {
  const getAuthorizationHeader = vi.fn<() => string | null>();

  beforeEach(() => {
    getAuthorizationHeader.mockReset();

    TestBed.configureTestingModule({
      providers: [
        {
          provide: AuthSessionService,
          useValue: {
            getAuthorizationHeader,
          },
        },
      ],
    });
  });

  it('adds the bearer token to the Authorization header when a session exists', async () => {
    getAuthorizationHeader.mockReturnValue('Bearer token-123');

    const request = new HttpRequest('GET', '/api/work-orders');
    let forwardedRequest: HttpRequest<unknown> | undefined;

    const response$ = TestBed.runInInjectionContext(() => authInterceptor(request, (nextRequest) => {
      forwardedRequest = nextRequest;
      return of(new HttpResponse({ status: 200 }));
    }));

    await lastValueFrom(response$);

    expect(getAuthorizationHeader).toHaveBeenCalledOnce();
    expect(forwardedRequest).toBeDefined();
    expect(forwardedRequest).not.toBe(request);
    expect(forwardedRequest?.headers.get('Authorization')).toBe('Bearer token-123');
  });

  it('leaves the request unchanged when there is no active token', async () => {
    getAuthorizationHeader.mockReturnValue(null);

    const request = new HttpRequest('GET', '/api/work-orders');
    let forwardedRequest: HttpRequest<unknown> | undefined;

    const response$ = TestBed.runInInjectionContext(() => authInterceptor(request, (nextRequest) => {
      forwardedRequest = nextRequest;
      return of(new HttpResponse({ status: 200 }));
    }));

    await lastValueFrom(response$);

    expect(getAuthorizationHeader).toHaveBeenCalledOnce();
    expect(forwardedRequest).toBe(request);
    expect(forwardedRequest?.headers.has('Authorization')).toBe(false);
  });
});
