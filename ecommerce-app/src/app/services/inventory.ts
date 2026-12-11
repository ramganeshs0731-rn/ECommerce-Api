import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../environments/environment';
import { AdjustStockRequest, InventoryItem, SetStockRequest } from '../models/inventory';

@Injectable({ providedIn: 'root' })
export class InventoryService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/inventory`;

  readonly items = signal<InventoryItem[]>([]);
  readonly loading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  readonly lowStockItems = computed(() =>
    this.items().filter((i) => i.availableStock > 0 && i.availableStock <= i.reorderLevel)
  );

  readonly outOfStockItems = computed(() =>
    this.items().filter((i) => i.availableStock === 0)
  );

  readonly alertCount = computed(
    () => this.lowStockItems().length + this.outOfStockItems().length
  );

  loadAll() {
    this.loading.set(true);
    this.error.set(null);

    return this.http.get<InventoryItem[]>(this.baseUrl).pipe(
      tap({
        next: (data) => {
          this.items.set(data);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Failed to load inventory.');
          this.loading.set(false);
        }
      })
    );
  }

  adjustStock(productId: number, payload: AdjustStockRequest) {
    this.error.set(null);
    return this.http.patch<InventoryItem>(`${this.baseUrl}/products/${productId}/adjust`, payload).pipe(
      tap({
        next: (updated) => this.upsertItem(updated),
        error: (err) => this.error.set(err?.error?.message ?? 'Stock adjustment failed.')
      })
    );
  }

  setStock(productId: number, payload: SetStockRequest) {
    this.error.set(null);
    return this.http.put<InventoryItem>(`${this.baseUrl}/products/${productId}/stock`, payload).pipe(
      tap({
        next: (updated) => this.upsertItem(updated),
        error: (err) => this.error.set(err?.error?.message ?? 'Stock update failed.')
      })
    );
  }

  private upsertItem(updated: InventoryItem) {
    this.items.update((current) => {
      const exists = current.some((x) => x.productId === updated.productId);
      return exists
        ? current.map((x) => (x.productId === updated.productId ? updated : x))
        : [...current, updated];
    });
  }
}