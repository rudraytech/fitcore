import { Component, EventEmitter, inject, Output } from '@angular/core';
import { AuthService } from '../../../core/services/auth';

@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.scss',
})
export class Header {
   private readonly authService = inject(AuthService);

   @Output() menuToggle = new EventEmitter<void>();

  get userEmail(): string {
    return localStorage.getItem('email') || 'Administrator';
  }

  get userName(): string {
    return this.authService.getFullName() || 'User';
  }

  get userInitials(): string {
    const name = this.userName.split(' ').filter(Boolean);

    return name
      .slice(0, 2)
      .map(x => x.charAt(0).toUpperCase())
      .join('');
  }

  get userRole(): string {
    return this.authService.getRoles()[0];
  }

  logout(): void {
    this.authService.logout();
  }
}
