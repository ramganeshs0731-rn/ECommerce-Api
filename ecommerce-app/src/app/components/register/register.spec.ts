import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { RegisterComponent } from './register';
import { AuthService } from '../../services/auth';

describe('RegisterComponent', () => {
  let fixture: ComponentFixture<RegisterComponent>;
  let component: RegisterComponent;
  let mockAuth: { register: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    mockAuth = {
      register: vi.fn().mockReturnValue(of({
        userId: 2,
        fullName: 'New User',
        email: 'new@ecommerce.local',
        role: 'Customer',
        token: 'jwt-token',
        expiresAtUtc: '2026-12-08T14:00:00Z'
      }))
    };

    await TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: mockAuth }]
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should reject short passwords', () => {
    component.model = {
      name: 'Asha',
      email: 'asha@example.com',
      password: '123',
      role: 'Customer'
    };
    component.onSubmit();
    expect(mockAuth.register).not.toHaveBeenCalled();
    expect(component.errorMessage).toBeTruthy();
  });

  it('should register when form values are valid', () => {
    component.model = {
      name: 'Asha',
      email: 'asha@example.com',
      password: 'Password123!',
      role: 'Customer'
    };
    component.onSubmit();
    expect(mockAuth.register).toHaveBeenCalledTimes(1);
    expect(mockAuth.register).toHaveBeenCalledWith({
      name: 'Asha',
      email: 'asha@example.com',
      password: 'Password123!',
      role: 'Customer'
    });
  });

  it('should pass Admin role when selected', () => {
    component.model = {
      name: 'Admin User',
      email: 'admin@ecommerce.local',
      password: 'Password123!',
      role: 'Admin'
    };
    component.onSubmit();
    expect(mockAuth.register).toHaveBeenCalledWith({
      name: 'Admin User',
      email: 'admin@ecommerce.local',
      password: 'Password123!',
      role: 'Admin'
    });
  });
});