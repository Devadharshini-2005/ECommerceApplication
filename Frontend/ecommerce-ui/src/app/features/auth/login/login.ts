
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  email = '';
  password = '';

  errorMessage = '';
  isLoading = false;

  ngOnInit(): void {
    if (this.router.parseUrl(this.router.url).queryParams['sessionExpired'] === 'true') {
      this.errorMessage = 'Your session expired. Please sign in again.';
    }
  }

  onLogin(): void {
    this.errorMessage = '';

    if (!this.email.trim() || !this.password) {
      this.errorMessage = 'Please enter email and password.';
      return;
    }

    this.isLoading = true;

    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({
      next: response => {
        this.isLoading = false;

        if (response.role === 'Admin') {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/customer']);
        }
      },
      error: error => {
        this.isLoading = false;
        this.errorMessage = getHttpErrorMessage(
          error,
          'Login failed. Please try again.'
        );
      }
    });
  }
}
