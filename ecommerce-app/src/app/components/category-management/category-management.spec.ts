import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { CategoryManagementComponent } from './category-management';
import { CategoryService } from '../../services/category';

describe('CategoryManagementComponent', () => {
  let fixture: ComponentFixture<CategoryManagementComponent>;
  let component: CategoryManagementComponent;
  let mockService: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    mockService = {
      getAll: vi.fn().mockReturnValue(of([
        { categoryId: 1, categoryName: 'Electronics', description: 'Tech', isActive: true }
      ])),
      create: vi.fn().mockReturnValue(of({ categoryId: 2, categoryName: 'Books', isActive: true })),
      update: vi.fn().mockReturnValue(of(void 0)),
      delete: vi.fn().mockReturnValue(of(void 0))
    };

    await TestBed.configureTestingModule({
      imports: [CategoryManagementComponent],
      providers: [{ provide: CategoryService, useValue: mockService }]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load categories on init', () => {
    expect(mockService.getAll).toHaveBeenCalledTimes(1);
    expect(component.categories.length).toBe(1);
  });

  it('should create a category on submit', () => {
    component.formModel = { categoryName: 'Books', description: 'Fiction', isActive: true };
    component.saveCategory();
    expect(mockService.create).toHaveBeenCalledWith({
      categoryName: 'Books',
      description: 'Fiction',
      isActive: true
    });
  });

  it('should show error when getAll fails', () => {
    mockService.getAll.mockReturnValueOnce(throwError(() => new Error('Network error')));
    component.loadCategories();
    expect(component.errorMessage).toBe('Failed to load categories.');
  });
});