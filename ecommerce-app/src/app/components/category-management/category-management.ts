import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Category, CreateCategoryRequest } from '../../models/category.model';
import { CategoryService } from '../../services/category';
import { StatusLabelPipe } from '../../pipes/status-label-pipe';
import { HighlightInactiveDirective } from '../../directives/highlight-inactive';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [CommonModule, FormsModule, StatusLabelPipe, HighlightInactiveDirective],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagementComponent implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly cdr = inject(ChangeDetectorRef);

  categories: Category[] = [];
  editingId: number | null = null;
  errorMessage = '';

  formModel: CreateCategoryRequest = {
    categoryName: '',
    description: '',
    isActive: true
  };

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.errorMessage = '';
    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories = [...data];
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Failed to load categories.';
        this.cdr.markForCheck();
      }
    });
  }

  saveCategory(): void {
    const trimmed = this.formModel.categoryName.trim();
    if (!trimmed) {
      this.errorMessage = 'Category name is required.';
      this.cdr.markForCheck();
      return;
    }

    this.errorMessage = '';
    const payload: CreateCategoryRequest = {
      categoryName: trimmed,
      description: this.formModel.description?.trim() || null,
      isActive: this.formModel.isActive
    };

    if (this.editingId !== null) {
      const currentId = this.editingId;
      this.categoryService.update(currentId, payload).subscribe({
        next: () => {
          this.categories = this.categories.map((c) =>
            c.categoryId === currentId ? { ...c, ...payload, categoryId: currentId } : c
          );
          this.resetForm();
          this.cdr.markForCheck();
          this.loadCategories();
        },
        error: () => {
          this.errorMessage = 'Failed to update category.';
          this.cdr.markForCheck();
        }
      });
    } else {
      this.categoryService.create(payload).subscribe({
        next: (created) => {
          if (created) {
            this.categories = [...this.categories, created];
          }
          this.resetForm();
          this.cdr.markForCheck();
          this.loadCategories();
        },
        error: () => {
          this.errorMessage = 'Failed to create category.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  startEdit(category: Category): void {
    this.editingId = category.categoryId;
    this.formModel = {
      categoryName: category.categoryName,
      description: category.description ?? '',
      isActive: category.isActive
    };
  }

  deleteCategory(id: number): void {
    this.errorMessage = '';
    this.categoryService.delete(id).subscribe({
      next: () => {
        this.categories = this.categories.filter((c) => c.categoryId !== id);
        if (this.editingId === id) {
          this.resetForm();
        }
        this.cdr.markForCheck();
        this.loadCategories();
      },
      error: () => {
        this.errorMessage = 'Failed to delete category.';
        this.cdr.markForCheck();
      }
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.formModel = {
      categoryName: '',
      description: '',
      isActive: true
    };
  }
}