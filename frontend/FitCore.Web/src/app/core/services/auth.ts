
import { inject, Injectable } from '@angular/core';
import { HttpBackend, HttpClient } from '@angular/common/http';
import { finalize, Observable, shareReplay, tap } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  LoginCommand,
  AuthResponse
} from '../models/generated/api-models';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly router = inject(Router);
  
  private readonly apiUrl = `${environment.apiUrl}/Authentication`;

  private refreshRequest$: Observable<AuthResponse> | null = null;

  private readonly TOKEN_KEY = 'accessToken';
  private readonly REFRESH_TOKEN_KEY = 'refreshToken';
  private readonly USER_ID_KEY = 'userId';
  private readonly USER_NAME_KEY = 'fullName';
  private readonly EMAIL_KEY = 'email';
  private readonly GYM_ID_KEY = 'gymId';
  private readonly BRANCH_ID_KEY = 'branchId';
  private readonly ROLES_KEY = 'roles';
  private readonly TOKEN_EXPIRY_KEY = 'accessTokenExpiresAtUtc';
  private readonly rawHttp: HttpClient;

  constructor(private http: HttpClient, handler: HttpBackend) {
     this.rawHttp = new HttpClient(handler);
  }

  // ==============================
  // LOGIN
  // ==============================

  login(email: string, password: string): Observable<AuthResponse> {

    const command = new LoginCommand({
      email: email,
      password: password
    });

    return this.http.post<AuthResponse>(
      `${this.apiUrl}/login`,
      command.toJSON()
    ).pipe(
      tap(response => this.saveAuthData(response))
    );
  }

  refreshSession(): Observable<AuthResponse> {

  // Reuse an existing refresh request.
  if (this.refreshRequest$) {
    return this.refreshRequest$;
  }

  const refreshToken = this.getRefreshToken();

  if (!refreshToken) {
    throw new Error('Refresh token is not available.');
  }

  const request$ = this.rawHttp.post<AuthResponse>(
    `${this.apiUrl}/refresh`,
    { refreshToken }
  ).pipe(
    tap(response => this.saveAuthData(response)),

    finalize(() => {
      this.refreshRequest$ = null;
    }),

    shareReplay(1)
  );

  this.refreshRequest$ = request$;

  return request$;
}

  // ==============================
  // SAVE AUTHENTICATION DATA
  // ==============================

  private saveAuthData(response: AuthResponse): void {

    if (!response.accessToken) {
      throw new Error('Access token was not returned by the API.');
    }

    localStorage.setItem(
      this.TOKEN_KEY,
      response.accessToken
    );

    this.setStorageItem(
      this.REFRESH_TOKEN_KEY,
      response.refreshToken
    );

    this.setStorageItem(
      this.USER_ID_KEY,
      response.userId
    );

    this.setStorageItem(
      this.USER_NAME_KEY,
      response.fullName
    );

    this.setStorageItem(
      this.EMAIL_KEY,
      response.email
    );

    this.setStorageItem(
      this.GYM_ID_KEY,
      response.gymId
    );

    this.setStorageItem(
      this.BRANCH_ID_KEY,
      response.branchId
    );

    this.setStorageItem(
      this.TOKEN_EXPIRY_KEY,
      response.accessTokenExpiresAtUtc
        ? new Date(response.accessTokenExpiresAtUtc).toISOString()
        : null
    );

    localStorage.setItem(
      this.ROLES_KEY,
      JSON.stringify(response.roles ?? [])
    );
  }

  private setStorageItem(key: string, value: unknown): void {

    if (value !== undefined && value !== null) {
      localStorage.setItem(key, String(value));
    } else {
      localStorage.removeItem(key);
    }
  }

  // ==============================
  // GET AUTHENTICATION DATA
  // ==============================

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_TOKEN_KEY);
  }

  getUserId(): string | null {
    return localStorage.getItem(this.USER_ID_KEY);
  }

  getFullName(): string | null {
    return localStorage.getItem(this.USER_NAME_KEY);
  }

  getEmail(): string | null {
    return localStorage.getItem(this.EMAIL_KEY);
  }

  getGymId(): string | null {
    return localStorage.getItem(this.GYM_ID_KEY);
  }

  getBranchId(): string | null {
    return localStorage.getItem(this.BRANCH_ID_KEY);
  }

  getRoles(): string[] {

    const roles = localStorage.getItem(this.ROLES_KEY);

    if (!roles) {
      return [];
    }

    try {
      return JSON.parse(roles) as string[];
    } catch {
      return [];
    }
  }

  getTokenExpiry(): Date | null {

    const expiry = localStorage.getItem(this.TOKEN_EXPIRY_KEY);

    return expiry ? new Date(expiry) : null;
  }

  // ==============================
  // ROLE MANAGEMENT
  // ==============================

  hasRole(role: string): boolean {
    return this.getRoles().includes(role);
  }

  hasAnyRole(roles: string[]): boolean {
    return roles.some(role => this.hasRole(role));
  }

  // ==============================
  // AUTHENTICATION STATUS
  // ==============================

  isLoggedIn(): boolean {

    const token = this.getToken();

    if (!token) {
      return false;
    }

    const expiry = this.getTokenExpiry();

    if (expiry && expiry.getTime() <= Date.now()) {
      this.logout();
      return false;
    }

    return true;
  }

  // ==============================
  // LOGOUT
  // ==============================

  logout(): void {

    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_TOKEN_KEY);
    localStorage.removeItem(this.USER_ID_KEY);
    localStorage.removeItem(this.USER_NAME_KEY);
    localStorage.removeItem(this.EMAIL_KEY);
    localStorage.removeItem(this.GYM_ID_KEY);
    localStorage.removeItem(this.BRANCH_ID_KEY);
    localStorage.removeItem(this.ROLES_KEY);
    localStorage.removeItem(this.TOKEN_EXPIRY_KEY);

    this.router.navigateByUrl('/login', {replaceUrl: true});
  }
}
