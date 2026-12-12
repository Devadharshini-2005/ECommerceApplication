import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { CategoryService } from '../../../core/services/category.service';
import { Category } from '../../../models/category.model';
import { Categories } from './categories';

describe('Categories', () => {
  let component: Categories;
  let fixture: ComponentFixture<Categories>;
  let service: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  const category: Category = {
    categoryId: 3,
    categoryName: 'Books',
    description: 'Printed books'
  };

  beforeEach(async () => {
    service = {
      getAll: vi.fn(() => of([category])),
      create: vi.fn(() => of(category)),
      update: vi.fn(() => of(category)),
      delete: vi.fn(() => of(undefined))
    };
    await TestBed.configureTestingModule({
      imports: [Categories],
      providers: [{ provide: CategoryService, useValue: service }]
    }).compileComponents();
    fixture = TestBed.createComponent(Categories);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads categories on initialization', () => {
    expect(component.categories).toEqual([category]);
    expect(service.getAll).toHaveBeenCalledOnce();
    expect(fixture.nativeElement.textContent).toContain('Books');
    expect(
      fixture.nativeElement.querySelector('input[name="categoryName"]').required
    ).toBe(true);
  });

  it('renders empty and retryable category list states', () => {
    service.getAll.mockReturnValueOnce(of([]));
    component.loadCategories();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('No categories available.');

    service.getAll.mockReturnValueOnce(
      throwError(() => new Error('offline'))
    );
    component.loadCategories();
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent)
      .toContain('Unable to load categories.');
    expect(fixture.nativeElement.textContent).toContain('Try Again');
  });

  it('creates a category, resets the form, and reloads the list', () => {
    component.form = { categoryName: 'Games', description: 'Board games' };
    const request = component.form;
    component.save();

    expect(service.create).toHaveBeenCalledWith(request);
    expect(component.successMessage).toBe('Category saved successfully.');
    expect(component.form.categoryName).toBe('');
    expect(service.getAll).toHaveBeenCalledTimes(2);
  });

  it('edits and updates a category', () => {
    component.edit(category);
    expect(component.editingId).toBe(category.categoryId);
    component.form.categoryName = 'Updated books';
    const request = component.form;
    component.save();

    expect(service.update).toHaveBeenCalledWith(category.categoryId, request);
  });

  it('reports load, save, and delete errors and respects delete confirmation', () => {
    service.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadCategories();
    expect(component.listErrorMessage).toBe('Unable to load categories.');

    service.create.mockReturnValueOnce(throwError(() => ({
      status: 400,
      error: { message: 'Invalid category' }
    })));
    component.save();
    expect(component.errorMessage).toBe('Invalid category');

    vi.stubGlobal('confirm', vi.fn(() => false));
    component.delete(3);
    expect(service.delete).not.toHaveBeenCalled();

    vi.stubGlobal('confirm', vi.fn(() => true));
    service.delete.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.delete(3);
    expect(component.errorMessage).toBe('Unable to delete category.');
    vi.unstubAllGlobals();
  });

  it('confirms successful deletion and reloads categories', () => {
    vi.stubGlobal('confirm', vi.fn(() => true));
    component.delete(category.categoryId);

    expect(service.delete).toHaveBeenCalledWith(category.categoryId);
    expect(component.successMessage).toBe('Category deleted.');
    expect(service.getAll).toHaveBeenCalledTimes(2);
    vi.unstubAllGlobals();
  });
});
