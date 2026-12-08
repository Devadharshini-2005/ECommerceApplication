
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

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/Auth`;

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

    localStorage.setItem(
      'ecommerce_token',
      response.token
    );

    const user: AuthUser = {
      userId: response.userId,
      fullName: response.fullName,
      email: response.email,
      role: response.role
    };

    localStorage.setItem(
      'ecommerce_user',
      JSON.stringify(user)
    );
  }

  // Get JWT token
  getToken(): string | null {

    return localStorage.getItem('ecommerce_token');
  }

  // Get logged-in user
  getUser(): AuthUser | null {

    const user = localStorage.getItem('ecommerce_user');

    return user ? JSON.parse(user) as AuthUser : null;
  }

  // Get user role
  getRole(): string | null {

    return this.getUser()?.role ?? null;
  }

  // Check login status
  isLoggedIn(): boolean {

    return !!this.getToken();
  }

  // Logout user
  logout(): void {

    localStorage.removeItem('ecommerce_token');

    localStorage.removeItem('ecommerce_user');
  }
}
