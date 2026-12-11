import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Category } from '../models/category.model';
import { environment } from '../environments/environment';

interface RawCategory {
  categoryId?: number;
  CategoryId?: number;
  id?: number;
  categoryName?: string;
  CategoryName?: string;
  name?: string;
  isActive?: boolean;
  IsActive?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly baseApiUrl =
    (environment as { apiUrl?: string }).apiUrl ?? 'https://localhost:7001/api';
  private readonly apiUrl = `${this.baseApiUrl}/categories`;

  getAll(): Observable<Category[]> {
    return this.http.get<unknown>(this.apiUrl).pipe(
      map((raw: unknown): Category[] => {
        const list = Array.isArray(raw)
          ? raw
          : Array.isArray((raw as { items?: unknown[] })?.items)
            ? (raw as { items: unknown[] }).items
            : Array.isArray((raw as { Items?: unknown[] })?.Items)
              ? (raw as { Items: unknown[] }).Items
              : [];

        return (list as RawCategory[]).map((c) => this.normalizeCategory(c));
      })
    );
  }

  create(payload: Partial<Category>): Observable<Category> {
    return this.http
      .post<RawCategory>(this.apiUrl, payload)
      .pipe(map((raw) => this.normalizeCategory(raw)));
  }

  update(id: number, payload: Partial<Category>): Observable<Category | void> {
    return this.http
      .put<RawCategory | null>(`${this.apiUrl}/${id}`, payload)
      .pipe(map((raw) => (raw ? this.normalizeCategory(raw) : undefined)));
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  private normalizeCategory(c: RawCategory): Category {
    return {
      categoryId: c.categoryId ?? c.CategoryId ?? c.id ?? 0,
      categoryName: c.categoryName ?? c.CategoryName ?? c.name ?? '',
      isActive: c.isActive ?? c.IsActive ?? true
    };
  }
}