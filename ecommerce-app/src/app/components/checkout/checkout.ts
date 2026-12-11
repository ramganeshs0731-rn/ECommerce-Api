import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { OrderService } from '../../services/order';
import { CartService } from '../../services/Cart';
import { OrderResponse } from '../../models/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class CheckoutComponent {
  private readonly fb = inject(FormBuilder);
  private readonly orderService = inject(OrderService);
  private readonly cartService = inject(CartService);
  private readonly router = inject(Router);

  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly placedOrder = signal<OrderResponse | null>(null);

  readonly checkoutForm = this.fb.nonNullable.group({
    deliveryAddress: ['', [Validators.required, Validators.minLength(8)]],
    paymentMethod: ['Card', Validators.required],
    simulatePaymentSuccess: [true]
  });

  submitCheckout(): void {
    this.errorMessage.set(null);

    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    const payload = this.checkoutForm.getRawValue();

    this.orderService
      .checkout(payload)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: (order: OrderResponse) => {
          this.placedOrder.set(order);
          this.cartService.loadCart().subscribe({ error: () => {} });
          this.router.navigate(['/orders', order.orderId], {
            state: { justPlaced: true, order }
          });
        },
        error: (err: unknown) => {
          const httpErr = err as { error?: { message?: string; title?: string } };
          const message =
            httpErr?.error?.message ||
            httpErr?.error?.title ||
            'Unable to complete checkout. Please verify your cart and try again.';
          this.errorMessage.set(message);
        }
      });
  }
}