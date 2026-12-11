import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../environments/environment';
import { DashboardReport, DashboardSummary } from '../models/dashboard';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/dashboard`;

  readonly summary = signal<DashboardSummary | null>(null);
  readonly report = signal<DashboardReport | null>(null);
  readonly loading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  readonly totalSales = computed(() => this.summary()?.totalSales ?? 0);
  readonly totalOrders = computed(() => this.summary()?.totalOrders ?? 0);
  readonly totalProducts = computed(() => this.summary()?.totalProducts ?? 0);
  readonly totalCustomers = computed(() => this.summary()?.totalCustomers ?? 0);

  loadSummary() {
    this.loading.set(true);
    this.error.set(null);

    return this.http.get<DashboardSummary>(`${this.baseUrl}/summary`).pipe(
      tap({
        next: (data) => {
          this.summary.set(data);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Failed to load dashboard summary.');
          this.loading.set(false);
        }
      })
    );
  }

  loadReport() {
    this.loading.set(true);
    this.error.set(null);

    return this.http.get<DashboardReport>(`${this.baseUrl}/report`).pipe(
      tap({
        next: (data) => {
          this.report.set(data);
          this.summary.set(data.summary);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Failed to load dashboard report.');
          this.loading.set(false);
        }
      })
    );
  }
}