import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { CategoryManagementComponent } from './components/category-management/category-management';
import { ProductManagementComponent } from './components/product-management/product-management';
import { ProductDetailsComponent } from './components/product-details/product-details';
import { ShoppingCartComponent } from './components/shopping-cart/shopping-cart';
import { CheckoutComponent } from './components/checkout/checkout';
import { OrdersComponent } from './components/orders/orders';
import { OrderDetailsComponent } from './components/order-details/order-details';
import { AdminDashboardComponent } from './components/admin-dashboard/admin-dashboard';
import { InventoryManagementComponent } from './components/inventory-management/inventory-management';
import { authGuard } from './guards/auth-guard';
import { adminGuard } from './guards/admin-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'categories', component: CategoryManagementComponent, canActivate: [authGuard, adminGuard] },
  { path: 'products', component: ProductManagementComponent, canActivate: [authGuard] },
  { path: 'products/:id', component: ProductDetailsComponent, canActivate: [authGuard] },
  { path: 'cart', component: ShoppingCartComponent, canActivate: [authGuard] },
  { path: 'checkout', component: CheckoutComponent, canActivate: [authGuard] },
  { path: 'orders', component: OrdersComponent, canActivate: [authGuard] },
  { path: 'orders/:id', component: OrderDetailsComponent, canActivate: [authGuard] },
  { path: 'admin/dashboard', component: AdminDashboardComponent, canActivate: [authGuard, adminGuard] },
  { path: 'admin/inventory', component: InventoryManagementComponent, canActivate: [authGuard, adminGuard] },
  { path: '**', redirectTo: 'login' }
];