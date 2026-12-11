import { CurrencyPipe } from '@angular/common';
import { Component, computed, effect, inject, OnInit, signal } from '@angular/core';
import { DashboardService } from '../../services/dashboard';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  readonly summary = this.dashboardService.summary;
  readonly report = this.dashboardService.report;
  readonly loading = this.dashboardService.loading;
  readonly error = this.dashboardService.error;

  readonly selectedStatusFilter = signal<string>('ALL');

  readonly filteredOrderStatuses = computed(() => {
    const list = this.report()?.orderStatusBreakdown ?? [];
    const filter = this.selectedStatusFilter();
    return filter === 'ALL' ? list : list.filter((s) => s.orderStatus === filter);
  });

  constructor() {
    effect(() => {
      const lowCount = this.summary()?.lowStockCount ?? 0;
      const outCount = this.summary()?.outOfStockCount ?? 0;
      if (lowCount > 0 || outCount > 0) {
        console.debug(`[AdminDashboard] Stock alerts -> Low: ${lowCount}, Out: ${outCount}`);
      }
    });
  }

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    this.dashboardService.loadReport().subscribe();
  }
}