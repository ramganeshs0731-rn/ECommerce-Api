import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from './services/auth';
import { NavbarComponent } from './components/navbar/navbar';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, NavbarComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class AppComponent {
  readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  isAuthRoute = this.checkIsAuthRoute(this.router.url);

  constructor() {
    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => {
        this.isAuthRoute = this.checkIsAuthRoute(event.urlAfterRedirects);
      });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  private checkIsAuthRoute(url: string): boolean {
    const cleanUrl = url.split('?')[0];
    return cleanUrl === '/login' || cleanUrl === '/register';
  }
}