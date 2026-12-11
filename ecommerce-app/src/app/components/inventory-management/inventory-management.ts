import { Component, computed, effect, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InventoryItem } from '../../models/inventory';
import { InventoryService } from '../../services/inventory';

type FilterTab = 'All' | 'LowStock' | 'OutOfStock';

@Component({
  selector: 'app-inventory-management',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './inventory-management.html',
  styleUrl: './inventory-management.css'
})
export class InventoryManagementComponent implements OnInit {
  private readonly inventoryService = inject(InventoryService);

  readonly items = this.inventoryService.items;
  readonly lowStockItems = this.inventoryService.lowStockItems;
  readonly outOfStockItems = this.inventoryService.outOfStockItems;
  readonly loading = this.inventoryService.loading;
  readonly serviceError = this.inventoryService.error;

  readonly activeTab = signal<FilterTab>('All');
  readonly selectedProductId = signal<number | null>(null);
  readonly quantityDelta = signal<number>(1);
  readonly reorderLevelInput = signal<number | null>(null);
  readonly formError = signal<string | null>(null);
  readonly statusMessage = signal<string | null>(null);

  readonly visibleItems = computed(() => {
    switch (this.activeTab()) {
      case 'LowStock':
        return this.lowStockItems();
      case 'OutOfStock':
        return this.outOfStockItems();
      default:
        return this.items();
    }
  });

  constructor() {
    effect(() => {
      const list = this.items();
      if (list.length > 0 && this.selectedProductId() === null) {
        this.selectedProductId.set(list[0].productId);
      }
    });
  }

  ngOnInit(): void {
    this.inventoryService.loadAll().subscribe();
  }

  selectForAdjustment(item: InventoryItem): void {
    this.selectedProductId.set(item.productId);
    this.reorderLevelInput.set(item.reorderLevel);
    this.formError.set(null);
    this.statusMessage.set(null);
  }

  submitAdjustment(): void {
    this.formError.set(null);
    this.statusMessage.set(null);

    const productId = this.selectedProductId();
    const delta = Number(this.quantityDelta());
    const reorder = this.reorderLevelInput();

    if (!productId) {
      this.formError.set('Please select a product.');
      return;
    }
    if (!Number.isInteger(delta) || delta === 0) {
      this.formError.set('Adjustment quantity must be a non-zero integer.');
      return;
    }
    if (reorder !== null && reorder < 0) {
      this.formError.set('Reorder level cannot be negative.');
      return;
    }

    const currentItem = this.items().find((x) => x.productId === productId);
    if (currentItem && currentItem.availableStock + delta < 0) {
      this.formError.set(
        `Insufficient stock (${currentItem.availableStock} available) for adjustment of ${delta}.`
      );
      return;
    }

    this.inventoryService
      .adjustStock(productId, {
        quantityDelta: delta,
        reorderLevel: reorder
      })
      .subscribe({
        next: (updated) => {
          this.statusMessage.set(
            `Updated ${updated.productName}: stock is now ${updated.availableStock} (${updated.stockStatus}).`
          );
        }
      });
  }
}