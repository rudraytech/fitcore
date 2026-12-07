import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const authGuard: CanActivateFn = () => {

  // const router = inject(Router);

  // const token = localStorage.getItem('accessToken');

  // if (token) {
  //   return true;
  // }

  // return router.createUrlTree(['/login']);

  const router = inject(Router);

  const token = localStorage.getItem('accessToken');

  if (!token) {
    return router.createUrlTree(['/login']);
  }

  try {
    // Decode JWT payload
    const payload = JSON.parse(atob(token.split('.')[1]));

    // Check token expiration
    const expiry = payload.exp;

    if (!expiry || expiry * 1000 <= Date.now()) {
      localStorage.removeItem('accessToken');
      localStorage.removeItem('refreshToken');

      return router.createUrlTree(['/login']);
    }

    return true;

  } catch {
    // Invalid token
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');

    return router.createUrlTree(['/login']);
  }
};