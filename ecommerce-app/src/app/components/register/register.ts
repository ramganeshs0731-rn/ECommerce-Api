import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';
import { RegisterRequest, UserRole } from '../../models/auth';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class RegisterComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  model: RegisterRequest = {
    name: '',
    email: '',
    password: '',
    role: 'Customer' as UserRole
  };

  errorMessage = '';

  onSubmit(): void {
    const name = this.model.name.trim();
    const email = this.model.email.trim();
    const role = this.model.role;

    if (!name || !email || this.model.password.length < 8) {
      this.errorMessage = 'Enter name, valid email, and password of at least 8 characters.';
      this.cdr.markForCheck();
      return;
    }

    if (role !== 'Customer' && role !== 'Admin') {
      this.errorMessage = 'Role must be either Customer or Admin.';
      this.cdr.markForCheck();
      return;
    }

    this.errorMessage = '';
    this.authService.register({ name, email, password: this.model.password, role }).subscribe({
      next: (res) => {
        const target = res.role === 'Admin' ? '/categories' : '/products';
        this.router.navigate([target]);
      },
      error: () => {
        this.errorMessage = 'Registration failed. Email may already be in use.';
        this.cdr.markForCheck();
      }
    });
  }
}