import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Product } from '../models/product.model';
import { environment } from '../environments/environment';

export interface ProductQuery {
  search?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: 'name' | 'price';
  sortDir?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
}

export interface PagedProducts<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly baseApiUrl =
    (environment as { apiUrl?: string }).apiUrl ?? 'https://localhost:7001/api';
  private readonly apiUrl = `${this.baseApiUrl}/products`;

  getAll(): Observable<Product[]> {
    return this.http
      .get<unknown>(this.apiUrl)
      .pipe(map((raw) => this.extractArray(raw).map((p) => this.normalizeProduct(p))));
  }

  getById(id: number): Observable<Product> {
    return this.http
      .get<Record<string, unknown>>(`${this.apiUrl}/${id}`)
      .pipe(map((raw) => this.normalizeProduct(raw)));
  }

  searchCatalog(query: ProductQuery): Observable<PagedProducts<Product>> {
    let params = new HttpParams()
      .set('sortBy', query.sortBy ?? 'name')
      .set('sortDir', query.sortDir ?? 'asc')
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 20));

    if (query.search && query.search.trim().length > 0) {
      params = params.set('search', query.search.trim());
    }
    if (query.categoryId && query.categoryId > 0) {
      params = params.set('categoryId', String(query.categoryId));
    }
    if (query.minPrice !== undefined && query.minPrice !== null) {
      params = params.set('minPrice', String(query.minPrice));
    }
    if (query.maxPrice !== undefined && query.maxPrice !== null) {
      params = params.set('maxPrice', String(query.maxPrice));
    }

    return this.http.get<unknown>(`${this.apiUrl}/search`, { params }).pipe(
      map((raw: unknown): PagedProducts<Product> => {
        const obj = (raw ?? {}) as Record<string, unknown>;
        const rawItems = this.extractArray(raw);
        const items = rawItems.map((p) => this.normalizeProduct(p));

        const totalCount = Number(
          obj['totalCount'] ??
            obj['TotalCount'] ??
            obj['total'] ??
            obj['Total'] ??
            items.length
        );

        const page = Number(obj['page'] ?? obj['Page'] ?? query.page ?? 1);
        const pageSize = Number(
          obj['pageSize'] ?? obj['PageSize'] ?? query.pageSize ?? 20
        );

        return {
          items,
          totalCount: Number.isNaN(totalCount) ? items.length : totalCount,
          page: Number.isNaN(page) ? 1 : page,
          pageSize: Number.isNaN(pageSize) ? 20 : pageSize
        };
      })
    );
  }

  create(payload: Partial<Product>): Observable<Product> {
    return this.http
      .post<Record<string, unknown>>(this.apiUrl, payload)
      .pipe(map((raw) => this.normalizeProduct(raw)));
  }

  update(id: number, payload: Partial<Product>): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  private extractArray(raw: unknown): Record<string, unknown>[] {
    if (Array.isArray(raw)) {
      return raw as Record<string, unknown>[];
    }

    if (typeof raw === 'object' && raw !== null) {
      const obj = raw as Record<string, unknown>;
      for (const key of [
        'items',
        'Items',
        'data',
        'Data',
        'results',
        'Results',
        'products',
        'Products'
      ]) {
        if (Array.isArray(obj[key])) {
          return obj[key] as Record<string, unknown>[];
        }
      }
    }

    return [];
  }

  private normalizeProduct(p: Record<string, unknown>): Product {
    const categoryObj = (p['category'] ?? p['Category']) as
      | Record<string, unknown>
      | undefined;

    return {
      productId: Number(p['productId'] ?? p['ProductId'] ?? p['id'] ?? p['Id'] ?? 0),
      productName: String(
        p['productName'] ?? p['ProductName'] ?? p['name'] ?? p['Name'] ?? ''
      ),
      description: String(p['description'] ?? p['Description'] ?? ''),
      sku: String(p['sku'] ?? p['SKU'] ?? p['Sku'] ?? ''),
      price: Number(p['price'] ?? p['Price'] ?? 0),
      stockQuantity: Number(
        p['stockQuantity'] ?? p['StockQuantity'] ?? p['stock'] ?? p['Stock'] ?? 0
      ),
      categoryId: Number(
        p['categoryId'] ??
          p['CategoryId'] ??
          categoryObj?.['categoryId'] ??
          categoryObj?.['CategoryId'] ??
          categoryObj?.['id'] ??
          0
      ),
      categoryName: String(
        p['categoryName'] ??
          p['CategoryName'] ??
          categoryObj?.['categoryName'] ??
          categoryObj?.['CategoryName'] ??
          categoryObj?.['name'] ??
          categoryObj?.['Name'] ??
          ''
      ),
      isActive: Boolean(p['isActive'] ?? p['IsActive'] ?? true),
      createdAt: String(p['createdAt'] ?? p['CreatedAt'] ?? '')
    };
  }
}