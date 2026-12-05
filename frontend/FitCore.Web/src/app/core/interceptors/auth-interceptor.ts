import { inject } from '@angular/core';
import {
  HttpInterceptorFn
} from '@angular/common/http';

import {
  catchError,
  switchMap,
  throwError
} from 'rxjs';

import { AuthService } from '../services/auth';

export const authInterceptor: HttpInterceptorFn = (
  request,
  next
) => {

  const authService = inject(AuthService);

  const authUrl = '/api/Authentication/';

  // Don't refresh or attach a stale access token to authentication calls.
  if (
    request.url.includes(`${authUrl}login`) ||
    request.url.includes(`${authUrl}refresh`) ||
    request.url.includes(`${authUrl}logout`)
  ) {
    return next(request);
  }

  const accessToken = authService.getToken();

  const authRequest = accessToken
    ? request.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`
        }
      })
    : request;

  return next(authRequest).pipe(

    catchError(error => {

      if (
        error.status !== 401 ||
        !authService.getRefreshToken()
      ) {
        return throwError(() => error);
      }

      return authService.refreshSession().pipe(

        switchMap(response => {

          const retryRequest = request.clone({
            setHeaders: {
              Authorization: `Bearer ${response.accessToken}`
            }
          });

          return next(retryRequest);
        }),

        catchError(refreshError => {

          authService.logout();

          return throwError(() => refreshError);
        })
      );
    })
  );
};