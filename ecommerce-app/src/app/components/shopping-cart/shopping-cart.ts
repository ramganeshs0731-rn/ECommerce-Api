import { Component, OnInit, OnDestroy, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { Subject, finalize, takeUntil } from 'rxjs';
import { CartService } from '../../services/Cart';
import { Cart } from '../../models/cart';

@Component({
  selector: 'app-shopping-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './shopping-cart.html',
  styleUrl: './shopping-cart.css'
})
export class ShoppingCartComponent implements OnInit, OnDestroy {
  private readonly cartService = inject(CartService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly destroy$ = new Subject<void>();

  cart: Cart = { cartId: 0, items: [], totalItems: 0, totalAmount: 0 };
  loading = false;
  submitting = false;
  errorMessage = '';
  statusMessage = '';

  ngOnInit(): void {
    this.cartService.cart$
      .pipe(takeUntil(this.destroy$))
      .subscribe((cart: Cart) => {
        this.cart = cart;
        this.cdr.markForCheck();
      });

    this.fetchCart();
  }

  fetchCart(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.cartService
      .loadCart()
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: () => {
          this.loading = false;
          this.cdr.markForCheck();
        },
        error: (err: unknown) => {
          this.loading = false;
          this.errorMessage = this.extractErrorMessage(err, 'Failed to load shopping cart.');
          this.cdr.markForCheck();
        }
      });
  }

  updateQuantity(productId: number, nextQuantity: number): void {
    this.errorMessage = '';
    this.statusMessage = '';

    if (nextQuantity <= 0) {
      this.errorMessage = 'Quantity must be at least 1.';
      return;
    }

    this.cartService.updateQuantity(productId, nextQuantity).subscribe({
      next: () => {
        this.statusMessage = 'Cart quantity updated.';
        this.cdr.markForCheck();
      },
      error: (err: unknown) => {
        this.errorMessage = this.extractErrorMessage(err, 'Could not update quantity.');
        this.cdr.markForCheck();
      }
    });
  }

  removeItem(productId: number): void {
    this.errorMessage = '';
    this.statusMessage = '';

    this.cartService.removeItem(productId).subscribe({
      next: () => {
        this.statusMessage = 'Item removed from cart.';
        this.cdr.markForCheck();
      },
      error: (err: unknown) => {
        this.errorMessage = this.extractErrorMessage(err, 'Could not remove item.');
        this.cdr.markForCheck();
      }
    });
  }

  orderItem(productId: number, quantity: number): void {
    this.submitting = true;
    this.router.navigate(['/checkout'], {
      state: { orderItem: { productId, quantity } }
    });
  }

  orderAll(): void {
    if (this.cart.items.length === 0) {
      return;
    }

    this.submitting = true;
    this.router.navigate(['/checkout'], {
      state: { orderItem: null }
    });
  }

  private extractErrorMessage(err: unknown, fallback: string): string {
    if (typeof err === 'object' && err !== null && 'error' in err) {
      const payload = (err as { error?: { message?: string } }).error;
      if (payload?.message) {
        return payload.message;
      }
    }
    return fallback;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}