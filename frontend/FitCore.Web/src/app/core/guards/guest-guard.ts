import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const guestGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('accessToken');

  if (token) {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));

      if (payload.exp && payload.exp * 1000 > Date.now()) {
        return router.createUrlTree(['/dashboard']);
      }
    } catch {
      // Invalid token: allow login.
    }
  }

  return true;
};
