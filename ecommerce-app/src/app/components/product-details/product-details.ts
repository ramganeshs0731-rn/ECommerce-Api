import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Product } from '../../models/product.model';
import { ProductService } from '../../services/product';
import { CartService } from '../../services/Cart';
import { AuthService } from '../../services/auth';
import { StatusLabelPipe } from '../../pipes/status-label-pipe';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CommonModule, RouterLink, StatusLabelPipe],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly productService = inject(ProductService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly cartService = inject(CartService);
  readonly authService = inject(AuthService);

  product: Product | null = null;
  loading = true;
  errorMessage = '';
  actionMessage = '';

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const rawId = params.get('id');
      const id = Number(rawId);

      if (!rawId || Number.isNaN(id) || id <= 0) {
        this.loading = false;
        this.errorMessage = 'Invalid product ID.';
        this.cdr.markForCheck();
        return;
      }

      this.loading = true;
      this.errorMessage = '';
      this.actionMessage = '';

      this.productService.getById(id).subscribe({
        next: (data) => {
          this.product = data;
          this.loading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.errorMessage = 'Failed to load product details.';
          this.loading = false;
          this.cdr.markForCheck();
        }
      });
    });
  }

  addToCart(): void {
    if (!this.product) {
      return;
    }
    this.cartService.addItem(this.product);
    this.actionMessage = `${this.product.productName} added to cart.`;
    this.cdr.markForCheck();
  }

  removeFromCart(): void {
    if (!this.product || this.cartService.getQuantity(this.product.productId) <= 0) {
      return;
    }
    this.cartService.removeItem(this.product.productId);
    this.actionMessage = `${this.product.productName} removed from cart.`;
    this.cdr.markForCheck();
  }

  buyNow(): void {
    if (!this.product) {
      return;
    }
    this.cartService.buyProduct(this.product);
    this.actionMessage = `Purchased ${this.product.productName}.`;
    this.cdr.markForCheck();
  }
}