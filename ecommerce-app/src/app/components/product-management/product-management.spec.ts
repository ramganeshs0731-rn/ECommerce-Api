import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ProductManagementComponent } from './product-management';
import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';

describe('ProductManagementComponent', () => {
  let fixture: ComponentFixture<ProductManagementComponent>;
  let component: ProductManagementComponent;
  let mockProductService: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  let mockCategoryService: {
    getAll: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    mockProductService = {
      getAll: vi.fn().mockReturnValue(of([
        {
          productId: 3,
          productName: 'Wireless Mouse',
          description: 'Ergonomic wireless mouse',
          sku: 'SKU-WM-001',
          price: 799,
          stockQuantity: 25,
          createdAt: '2026-12-07T13:14:08Z',
          categoryId: 1,
          categoryName: 'Electronics',
          isActive: true
        }
      ])),
      create: vi.fn().mockReturnValue(of({})),
      update: vi.fn().mockReturnValue(of(void 0)),
      delete: vi.fn().mockReturnValue(of(void 0))
    };

    mockCategoryService = {
      getAll: vi.fn().mockReturnValue(of([
        { categoryId: 1, categoryName: 'Electronics', isActive: true }
      ]))
    };

    await TestBed.configureTestingModule({
      imports: [ProductManagementComponent],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: mockProductService },
        { provide: CategoryService, useValue: mockCategoryService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load products and categories on init', () => {
    expect(mockProductService.getAll).toHaveBeenCalledTimes(1);
    expect(mockCategoryService.getAll).toHaveBeenCalledTimes(1);
    expect(component.products[0].categoryName).toBe('Electronics');
  });

  it('should block creation when price is negative', () => {
    component.formModel = {
      productName: 'Bad Product',
      description: 'Desc',
      sku: 'SKU-BAD',
      price: -10,
      stockQuantity: 5,
      categoryId: 1,
      isActive: true
    };
    component.saveProduct();
    expect(mockProductService.create).not.toHaveBeenCalled();
    expect(component.errorMessage).toBeTruthy();
  });

  it('should create product on valid form submit', () => {
    component.formModel = {
      productName: 'Monitor',
      description: '24-inch IPS',
      sku: 'SKU-MON-24',
      price: 11999,
      stockQuantity: 8,
      categoryId: 1,
      isActive: true
    };
    component.saveProduct();
    expect(mockProductService.create).toHaveBeenCalledTimes(1);
  });
});