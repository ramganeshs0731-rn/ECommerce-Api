import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Product, CreateProductRequest } from '../../models/product.model';
import { Category } from '../../models/category.model';
import { ProductService, ProductQuery } from '../../services/product';
import { CategoryService } from '../../services/category';
import { CartService } from '../../services/Cart';
import { StatusLabelPipe } from '../../pipes/status-label-pipe';
import { HighlightInactiveDirective } from '../../directives/highlight-inactive';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, StatusLabelPipe, HighlightInactiveDirective],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagementComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly cartService = inject(CartService);
  readonly authService = inject(AuthService);

  products: Product[] = [];
  categories: Category[] = [];
  selectedCategoryId = 0;
  searchTerm = '';
  minPrice: number | null = null;
  maxPrice: number | null = null;
  sortOption = 'name-asc';
  totalCartItems = 0;
  editingId: number | null = null;
  errorMessage = '';
  statusMessage = '';

  formModel: CreateProductRequest = {
    productName: '',
    description: '',
    sku: '',
    price: 0,
    stockQuantity: 0,
    categoryId: 0,
    isActive: true
  };

  get filteredProducts(): Product[] {
    let list = [...this.products];

    const categoryId = Number(this.selectedCategoryId);
    if (categoryId > 0) {
      list = list.filter((p) => p.categoryId === categoryId);
    }

    const query = this.searchTerm.trim().toLowerCase();
    if (query) {
      list = list.filter(
        (p) =>
          p.productName.toLowerCase().includes(query) ||
          (p.description ?? '').toLowerCase().includes(query)
      );
    }

    if (this.minPrice !== null && this.minPrice !== undefined && !Number.isNaN(Number(this.minPrice))) {
      list = list.filter((p) => p.price >= Number(this.minPrice));
    }

    if (this.maxPrice !== null && this.maxPrice !== undefined && !Number.isNaN(Number(this.maxPrice))) {
      list = list.filter((p) => p.price <= Number(this.maxPrice));
    }

    if (this.sortOption === 'name-desc') {
      list.sort((a, b) => b.productName.localeCompare(a.productName));
    } else if (this.sortOption === 'price-asc') {
      list.sort((a, b) => a.price - b.price);
    } else if (this.sortOption === 'price-desc') {
      list.sort((a, b) => b.price - a.price);
    } else {
      list.sort((a, b) => a.productName.localeCompare(b.productName));
    }

    return list;
  }

  ngOnInit(): void {
    this.cartService.cart$.subscribe((cart) => {
      this.totalCartItems = cart.totalItems;
      this.cdr.markForCheck();
    });

    this.cartService.loadCart().subscribe({
      next: () => {
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      }
    });

    this.loadCategories();
    this.loadProducts();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories = [...data];
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Failed to load categories.';
        this.cdr.markForCheck();
      }
    });
  }

  loadProducts(): void {
    this.errorMessage = '';
    const [sortByRaw, sortDirRaw] = this.sortOption.split('-');
    const sortBy: 'name' | 'price' = sortByRaw === 'price' ? 'price' : 'name';
    const sortDir: 'asc' | 'desc' = sortDirRaw === 'desc' ? 'desc' : 'asc';

    const query: ProductQuery = {
      search: this.searchTerm.trim() || undefined,
      categoryId: Number(this.selectedCategoryId) > 0 ? Number(this.selectedCategoryId) : undefined,
      minPrice:
        this.minPrice !== null && this.minPrice !== undefined && String(this.minPrice) !== ''
          ? Number(this.minPrice)
          : undefined,
      maxPrice:
        this.maxPrice !== null && this.maxPrice !== undefined && String(this.maxPrice) !== ''
          ? Number(this.maxPrice)
          : undefined,
      sortBy,
      sortDir,
      page: 1,
      pageSize: 50
    };

    this.productService.searchCatalog(query).subscribe({
      next: (paged) => {
        this.products = [...paged.items];
        this.cdr.markForCheck();
      },
      error: () => {
        this.productService.getAll().subscribe({
          next: (data) => {
            this.products = [...data];
            this.cdr.markForCheck();
          },
          error: () => {
            this.errorMessage = 'Failed to load products.';
            this.cdr.markForCheck();
          }
        });
      }
    });
  }

  onFilterChange(): void {
    this.loadProducts();
    this.cdr.markForCheck();
  }

  saveProduct(): void {
    if (!this.authService.isAdmin()) {
      return;
    }

    const name = this.formModel.productName.trim();
    const sku = this.formModel.sku.trim();

    if (
      !name ||
      !sku ||
      this.formModel.price < 0 ||
      this.formModel.stockQuantity < 0 ||
      this.formModel.categoryId <= 0
    ) {
      this.errorMessage = 'Enter valid product name, SKU, price, stock, and category.';
      this.cdr.markForCheck();
      return;
    }

    this.errorMessage = '';
    this.statusMessage = '';
    const payload: CreateProductRequest = {
      productName: name,
      description: this.formModel.description?.trim() || null,
      sku,
      price: Number(this.formModel.price),
      stockQuantity: Number(this.formModel.stockQuantity),
      categoryId: Number(this.formModel.categoryId),
      isActive: this.formModel.isActive
    };

    const selectedCategoryName =
      this.categories.find((c) => c.categoryId === payload.categoryId)?.categoryName ?? '';

    if (this.editingId !== null) {
      const currentId = this.editingId;
      this.productService.update(currentId, payload).subscribe({
        next: () => {
          this.products = this.products.map((p) =>
            p.productId === currentId
              ? {
                  ...p,
                  ...payload,
                  productId: currentId,
                  categoryName: selectedCategoryName || p.categoryName
                }
              : p
          );
          this.resetForm();
          this.statusMessage = 'Product updated successfully.';
          this.cdr.markForCheck();
          this.loadProducts();
        },
        error: () => {
          this.errorMessage = 'Failed to update product.';
          this.cdr.markForCheck();
        }
      });
    } else {
      this.productService.create(payload).subscribe({
        next: (created) => {
          if (created) {
            this.products = [
              ...this.products,
              { ...created, categoryName: created.categoryName || selectedCategoryName }
            ];
          }
          this.resetForm();
          this.statusMessage = 'Product created successfully.';
          this.cdr.markForCheck();
          this.loadProducts();
        },
        error: () => {
          this.errorMessage = 'Failed to create product.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  startEdit(product: Product): void {
    if (!this.authService.isAdmin()) {
      return;
    }

    this.editingId = product.productId;
    this.formModel = {
      productName: product.productName,
      description: product.description ?? '',
      sku: product.sku,
      price: product.price,
      stockQuantity: product.stockQuantity,
      categoryId: product.categoryId,
      isActive: product.isActive
    };
  }

  deleteProduct(id: number): void {
    if (!this.authService.isAdmin()) {
      return;
    }

    this.errorMessage = '';
    this.statusMessage = '';
    this.productService.delete(id).subscribe({
      next: () => {
        this.products = this.products.filter((p) => p.productId !== id);
        if (this.editingId === id) {
          this.resetForm();
        }
        this.statusMessage = 'Product deleted.';
        this.cdr.markForCheck();
        this.loadProducts();
      },
      error: () => {
        this.errorMessage = 'Failed to delete product.';
        this.cdr.markForCheck();
      }
    });
  }

  addToCart(product: Product): void {
    this.errorMessage = '';
    this.statusMessage = '';

    this.cartService.addItem(product, 1).subscribe({
      next: (cart) => {
        this.totalCartItems = cart.totalItems;
        this.statusMessage = `${product.productName} added to cart.`;
        this.cdr.markForCheck();
      },
      error: (err: unknown) => {
        const httpErr = err as { error?: { message?: string } };
        this.errorMessage = httpErr?.error?.message || 'Could not add item to cart.';
        this.cdr.markForCheck();
      }
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.formModel = {
      productName: '',
      description: '',
      sku: '',
      price: 0,
      stockQuantity: 0,
      categoryId: 0,
      isActive: true
    };
  }
}