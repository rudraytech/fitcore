
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {

  // Login form
  loginForm: FormGroup;

  // UI states
  isLoading = false;
  showPassword = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {

    this.loginForm = this.fb.group({

      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      password: [
        '',
        [
          Validators.required
        ]
      ]

    });

  }

  // ==============================
  // FORM GETTERS
  // ==============================

  get email() {
    return this.loginForm.get('email');
  }

  get password() {
    return this.loginForm.get('password');
  }

  // ==============================
  // TOGGLE PASSWORD VISIBILITY
  // ==============================

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  // ==============================
  // LOGIN SUBMIT
  // ==============================

  onSubmit(): void {

    // Prevent invalid submission
    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    const email = this.loginForm.get('email')?.value;
    const password = this.loginForm.get('password')?.value;

    // Call .NET 8 Authentication API
    this.authService.login(email, password).subscribe({

      next: (response) => {

        this.isLoading = false;

        if (response?.accessToken) {

          // Authentication data is saved by AuthService.
          // Navigate to dashboard.
          this.router.navigate(['/dashboard']);

        } else {

          this.errorMessage =
            'Authentication failed. Access token was not returned.';

        }

      },

      error: (error) => {

        this.isLoading = false;

        console.error('Login API error:', error);

        this.errorMessage =
          error?.error?.detail ||
          error?.error?.title ||
          error?.error?.message ||
          'Invalid email or password. Please try again.';

      }

    });

  }

  // ==============================
  // CLEAR ERROR WHEN USER TYPES
  // ==============================

  clearError(): void {
    this.errorMessage = '';
  }

}
