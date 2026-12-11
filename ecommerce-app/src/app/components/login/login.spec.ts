import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { LoginComponent } from './login';
import { AuthService } from '../../services/auth';

describe('LoginComponent', () => {
  let fixture: ComponentFixture<LoginComponent>;
  let component: LoginComponent;
  let mockAuth: { login: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    mockAuth = {
      login: vi.fn().mockReturnValue(of({
        userId: 1,
        fullName: 'Demo Customer',
        email: 'customer@ecommerce.local',
        role: 'Customer',
        token: 'jwt-token',
        expiresAtUtc: '2026-12-08T14:00:00Z'
      }))
    };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: mockAuth }]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should reject empty login fields', () => {
    component.model = { email: '', password: '' };
    component.onSubmit();
    expect(mockAuth.login).not.toHaveBeenCalled();
    expect(component.errorMessage).toBeTruthy();
  });

  it('should call AuthService.login on valid input', () => {
    component.model = { email: 'customer@ecommerce.local', password: 'Password123!' };
    component.onSubmit();
    expect(mockAuth.login).toHaveBeenCalledTimes(1);
  });
});