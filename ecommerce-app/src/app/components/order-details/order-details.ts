import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { OrderService } from '../../services/order';
import { OrderResponse } from '../../models/order';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly orderService = inject(OrderService);

  readonly order = signal<OrderResponse | null>(null);
  readonly loading = signal(true);
  readonly cancelling = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly actionMessage = signal<string | null>(null);
  readonly justPlaced = signal(Boolean(history.state?.justPlaced));

  readonly canCancel = computed(() => {
    const current = this.order();
    if (!current) return false;
    const blocked = ['shipped', 'delivered', 'cancelled'];
    return !blocked.includes(current.orderStatus.toLowerCase());
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    const orderId = Number(idParam);

    if (!orderId || Number.isNaN(orderId)) {
      this.errorMessage.set('Invalid order ID.');
      this.loading.set(false);
      return;
    }

    this.fetchOrder(orderId);
  }

  fetchOrder(orderId: number): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.orderService
      .getOrderById(orderId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (data) => this.order.set(data),
        error: (err) => {
          this.errorMessage.set(
            err?.error?.message || err?.error?.title || 'Could not load order details.'
          );
        }
      });
  }

  cancelOrder(): void {
    const current = this.order();
    if (!current || this.cancelling()) return;

    this.cancelling.set(true);
    this.errorMessage.set(null);
    this.actionMessage.set(null);

    this.orderService
      .cancelOrder(current.orderId)
      .pipe(finalize(() => this.cancelling.set(false)))
      .subscribe({
        next: (updated) => {
          this.order.set(updated);
          this.justPlaced.set(false);
          this.actionMessage.set('Order cancelled successfully.');
        },
        error: (err) => {
          this.errorMessage.set(
            err?.error?.message || err?.error?.title || 'Unable to cancel this order.'
          );
        }
      });
  }
}