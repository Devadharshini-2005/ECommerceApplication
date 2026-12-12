
import {
  Component,
  inject,
  signal,
  computed,
  OnInit
} from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { DashboardService } from '../../../core/services/dashboard.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import { DashboardSummary } from '../../../models/dashboard-summary.model';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly dashboardService = inject(DashboardService);
  private readonly router = inject(Router);

  user = this.authService.getUser();

  // Dashboard state
  summary = signal<DashboardSummary | null>(null);

  loading = signal<boolean>(true);

  errorMessage = signal<string | null>(null);

  // Derived dashboard information
  hasDashboardData = computed(() => this.summary() !== null);

  totalProducts = computed(
    () => this.summary()?.totalProducts ?? 0
  );

  totalOrders = computed(
    () => this.summary()?.totalOrders ?? 0
  );

  totalRevenue = computed(
    () => this.summary()?.totalRevenue ?? 0
  );

  lowStockProducts = computed(
    () => this.summary()?.lowStockProducts ?? 0
  );

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.dashboardService.getSummary().subscribe({
      next: (data) => {
        this.summary.set(data);
        this.loading.set(false);
      },
      error: (error) => {
        console.error('Dashboard loading failed:', error);

        this.errorMessage.set(getHttpErrorMessage(
          error,
          'Unable to load dashboard statistics. Please try again.'
        ));

        this.loading.set(false);
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
