
import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './customer-dashboard.html',
  styleUrl: './customer-dashboard.css'
})
export class CustomerDashboard {
  private authService = inject(AuthService);
  private router = inject(Router);

  user = this.authService.getUser();

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
