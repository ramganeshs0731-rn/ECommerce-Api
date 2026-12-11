import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { ProductService } from './product';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [ProductService, provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should call POST /api/products', () => {
    const payload = {
      productName: 'Keyboard',
      description: 'Mechanical',
      sku: 'SKU-KB-01',
      price: 2499,
      stockQuantity: 12,
      categoryId: 1,
      isActive: true
    };

    service.create(payload).subscribe((res) => {
      expect(res.productName).toBe('Keyboard');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/products');
    expect(req.request.method).toBe('POST');
    req.flush({
      productId: 1,
      createdAt: '2026-12-07T12:00:00Z',
      categoryName: 'Electronics',
      ...payload
    });
  });
});