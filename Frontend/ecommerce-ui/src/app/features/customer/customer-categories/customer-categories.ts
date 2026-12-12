
import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

import { CategoryService } from '../../../core/services/category.service';
import { getHttpErrorMessage } from '../../../core/utils/http-error-message';
import { Category } from '../../../models/category.model';

@Component({
  selector: 'app-customer-categories',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './customer-categories.html',
  styleUrl: './customer-categories.css'
})
export class CustomerCategories implements OnInit {

  private readonly categoryService = inject(CategoryService);

  categories: Category[] = [];
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.errorMessage = getHttpErrorMessage(
          error,
          'Unable to load categories. Please try again.'
        );
        this.isLoading = false;
      }
    });
  }
}
