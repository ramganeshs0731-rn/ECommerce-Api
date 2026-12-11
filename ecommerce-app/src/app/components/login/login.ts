import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';
import { LoginRequest } from '../../models/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  model: LoginRequest = {
    email: '',
    password: ''
  };

  errorMessage = '';

  onSubmit(): void {
    const email = this.model.email.trim();
    if (!email || !this.model.password) {
      this.errorMessage = 'Email and password are required.';
      this.cdr.markForCheck();
      return;
    }

    this.errorMessage = '';
    this.authService.login({ email, password: this.model.password }).subscribe({
      next: (res) => {
        const target = res.role === 'Admin' ? '/categories' : '/products';
        this.router.navigate([target]);
      },
      error: () => {
        this.errorMessage = 'Invalid email or password.';
        this.cdr.markForCheck();
      }
    });
  }
}