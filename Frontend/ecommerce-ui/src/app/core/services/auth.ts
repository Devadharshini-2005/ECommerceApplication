
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  AuthUser
} from '../../models/auth.model';

function isAuthUser(value: unknown): value is AuthUser {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const user = value as Record<string, unknown>;
  return typeof user['userId'] === 'number' &&
    typeof user['fullName'] === 'string' &&
    typeof user['email'] === 'string' &&
    typeof user['role'] === 'string';
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/Auth`;
  private readonly tokenKey = 'ecommerce_token';
  private readonly userKey = 'ecommerce_user';
  private readonly expiresAtKey = 'ecommerce_token_expires_at';

  // Register new user
  register(data: RegisterRequest): Observable<AuthResponse> {

    return this.http.post<AuthResponse>(
      `${this.apiUrl}/register`,
      data
    ).pipe(
      tap(response => this.saveSession(response))
    );
  }

  // Login existing user
  login(data: LoginRequest): Observable<AuthResponse> {

    return this.http.post<AuthResponse>(
      `${this.apiUrl}/login`,
      data
    ).pipe(
      tap(response => this.saveSession(response))
    );
  }

  // Store token and user information
  private saveSession(response: AuthResponse): void {

    localStorage.setItem(this.tokenKey, response.token);
    localStorage.setItem(this.expiresAtKey, response.expiresAt);

    const user: AuthUser = {
      userId: response.userId,
      fullName: response.fullName,
      email: response.email,
      role: response.role
    };

    localStorage.setItem(this.userKey, JSON.stringify(user));
  }

  // Get JWT token
  getToken(): string | null {

    return localStorage.getItem(this.tokenKey);
  }

  // Get logged-in user
  getUser(): AuthUser | null {

    const user = localStorage.getItem(this.userKey);

    if (!user) {
      return null;
    }

    try {
      const parsed: unknown = JSON.parse(user);
      if (isAuthUser(parsed)) {
        return parsed;
      }

      this.logout();
      return null;
    } catch (error) {
      if (!(error instanceof SyntaxError)) {
        throw error;
      }

      this.logout();
      return null;
    }
  }

  // Get user role
  getRole(): string | null {

    return this.getUser()?.role ?? null;
  }

  // Check login status
  isLoggedIn(): boolean {

    const token = this.getToken();
    if (!token) {
      return false;
    }

    const expiresAt = localStorage.getItem(this.expiresAtKey);
    if (expiresAt) {
      const expiryTime = Date.parse(expiresAt);
      if (!Number.isFinite(expiryTime) || expiryTime <= Date.now()) {
        this.logout();
        return false;
      }
    }

    return true;
  }

  // Logout user
  logout(): void {

    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
    localStorage.removeItem(this.expiresAtKey);
  }
}
