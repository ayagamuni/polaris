import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthSessionService } from './auth-session.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(AuthSessionService);
  const authorization = session.getAuthorizationHeader();

  if (!authorization) {
    return next(request);
  }

  return next(request.clone({
    setHeaders: {
      Authorization: authorization,
    },
  }));
};
