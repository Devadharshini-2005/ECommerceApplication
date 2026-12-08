
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../../core/services/category.service';
import { Category, CategoryRequest } from '../../../models/category.model';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {
  private readonly service = inject(CategoryService);

  categories: Category[] = [];
  form: CategoryRequest = { categoryName: '', description: '' };
  editingId: number | null = null;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.service.getAll().subscribe({
      next: data => this.categories = data,
      error: () => this.errorMessage = 'Unable to load categories.'
    });
  }

  save(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const request = this.editingId === null
      ? this.service.create(this.form)
      : this.service.update(this.editingId, this.form);

    request.subscribe({
      next: () => {
        this.successMessage = 'Category saved successfully.';
        this.resetForm();
        this.loadCategories();
      },
      error: err => {
        this.errorMessage =
          err.error?.message ?? 'Unable to save category.';
      }
    });
  }

  edit(category: Category): void {
    this.editingId = category.categoryId;
    this.form = {
      categoryName: category.categoryName,
      description: category.description ?? ''
    };
  }

  delete(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) return;

    this.service.delete(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted.';
        this.loadCategories();
      },
      error: err => {
        this.errorMessage =
          err.error?.message ?? 'Unable to delete category.';
      }
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.form = { categoryName: '', description: '' };
  }
}
