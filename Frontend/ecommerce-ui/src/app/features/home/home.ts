import { Component, OnInit, inject } from '@angular/core';
import { ApiService, HealthResponse } from '../../core/services/api.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {
  private readonly apiService = inject(ApiService);

  apiStatus = 'Checking...';
  databaseStatus = 'Checking...';
  checkedAt = '';
  errorMessage = '';
  isLoading = false;

  ngOnInit(): void {
    this.checkConnection();
  }

  checkConnection(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.apiStatus = 'Checking...';
    this.databaseStatus = 'Checking...';

    this.apiService.checkHealth().subscribe({
      next: (response: HealthResponse) => {
        this.apiStatus = response.apiStatus;
        this.databaseStatus = response.databaseStatus;
        this.checkedAt = new Date(response.time).toLocaleString();
        this.isLoading = false;
      },
      error: () => {
        this.apiStatus = 'Unavailable';
        this.databaseStatus = 'Unknown';
        this.errorMessage = 'Could not reach the API. Check that the backend is running and the API URL is correct.';
        this.isLoading = false;
      }
    });
  }
}
