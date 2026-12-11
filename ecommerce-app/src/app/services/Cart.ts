import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../environments/environment';
import { Product } from '../models/product.model';
import { Cart, CartItem as CartLineItem } from '../models/cart';

export interface LocalCartItem {
  product: Product;
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/cart`;

  private readonly emptyCart: Cart = {
    cartId: 0,
    items: [],
    totalItems: 0,
    totalAmount: 0
  };

  private readonly itemsSubject = new BehaviorSubject<LocalCartItem[]>([]);
  readonly items$ = this.itemsSubject.asObservable();

  private readonly cartSubject = new BehaviorSubject<Cart>(this.emptyCart);
  readonly cart$: Observable<Cart> = this.cartSubject.asObservable();

  get items(): LocalCartItem[] {
    return this.itemsSubject.value;
  }

  private applyServerCart(cart: Cart | null | undefined): void {
    const safeCart = cart ?? this.emptyCart;
    const normalizedItems: CartLineItem[] = (safeCart.items ?? []).map((item) => ({
      ...item,
      subtotal: Number(item.subtotal ?? item.unitPrice * item.quantity)
    }));

    const localItems: LocalCartItem[] = normalizedItems.map((item) => ({
      product: {
        productId: item.productId,
        productName: item.productName,
        price: item.unitPrice,
        stockQuantity: item.stockQuantity
      } as Product,
      quantity: item.quantity
    }));

    this.itemsSubject.next(localItems);
    this.cartSubject.next({
      cartId: safeCart.cartId ?? 0,
      items: normalizedItems,
      totalItems: safeCart.totalItems ?? normalizedItems.reduce((sum, i) => sum + i.quantity, 0),
      totalAmount: safeCart.totalAmount ?? normalizedItems.reduce((sum, i) => sum + i.subtotal, 0)
    });
  }

  loadCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap((cart) => this.applyServerCart(cart))
    );
  }

  getQuantity(productId: number): number {
    return this.items.find((item) => item.product.productId === productId)?.quantity ?? 0;
  }

  getTotalCount(): number {
    return this.cartSubject.value.totalItems;
  }

  addItem(product: Product, quantity = 1): Observable<Cart> {
    return this.http
      .post<Cart>(`${this.apiUrl}/items`, {
        productId: product.productId,
        quantity
      })
      .pipe(tap((cart) => this.applyServerCart(cart)));
  }

  updateQuantity(productId: number, nextQuantity: number): Observable<Cart> {
    if (nextQuantity <= 0) {
      return this.removeItem(productId);
    }

    return this.http
      .put<Cart>(`${this.apiUrl}/items/${productId}`, {
        quantity: nextQuantity
      })
      .pipe(tap((cart) => this.applyServerCart(cart)));
  }

  removeItem(productId: number): Observable<Cart> {
    return this.http
      .delete<Cart>(`${this.apiUrl}/items/${productId}`)
      .pipe(tap((cart) => this.applyServerCart(cart)));
  }

  buyProduct(product: Product): Observable<Cart> {
    return this.removeItem(product.productId);
  }
}