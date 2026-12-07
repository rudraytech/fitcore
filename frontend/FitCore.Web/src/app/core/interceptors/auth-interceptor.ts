import { inject } from '@angular/core';
import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import {
  catchError,
  switchMap,
  throwError
} from 'rxjs';

import { AuthService } from '../services/auth';
import { Router } from '@angular/router';

export const authInterceptor: HttpInterceptorFn = (request, next) => {

  debugger;
  
  const authService = inject(AuthService);
  const router = inject(Router);

  const authUrl = '/api/Authentication/';

  // Don't intercept authentication endpoints.
  if (
    request.url.toLowerCase().includes(`${authUrl.toLowerCase()}login`) ||
    request.url.toLowerCase().includes(`${authUrl.toLowerCase()}refresh`) ||
    request.url.toLowerCase().includes(`${authUrl.toLowerCase()}logout`)
  ) {
    return next(request);
  }

  const accessToken = authService.getToken();
  const refreshToken = authService.getRefreshToken();

  // No tokens available: redirect to login.
  if (!accessToken && !refreshToken) {
    authService.logout();
    router.navigate(['/login']);

    return throwError(() =>
      new Error('Authentication required. Please login.')
    );
  }

  const authRequest = accessToken
    ? request.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`
        }
      })
    : request;

  return next(authRequest).pipe(

    catchError((error: HttpErrorResponse) => {

  console.log('Auth interceptor caught error:', error.status);
  console.log('Failed URL:', request.url);

  if (error.status !== 401) {
    return throwError(() => error);
  }

  const refreshToken = authService.getRefreshToken();

  if (!refreshToken) {
    console.log('No refresh token. Redirecting to login.');

    authService.logout();
    router.navigateByUrl('/login');

    return throwError(() => error);
  }

  console.log('Attempting token refresh...');

  return authService.refreshSession().pipe(

    switchMap(response => {
      console.log('Token refresh successful.');

      const retryRequest = request.clone({
        setHeaders: {
          Authorization: `Bearer ${response.accessToken}`
        }
      });

      return next(retryRequest);
    }),

    catchError(refreshError => {
      console.error('Token refresh failed:', refreshError);

      authService.logout();
      router.navigateByUrl('/login');

      return throwError(() => refreshError);
    })
  );
})
  );
};