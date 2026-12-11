import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { describe, it, expect, beforeEach } from 'vitest';
import { authGuard } from './auth-guard';
import { adminGuard } from './admin-guard';
import { AuthService } from '../services/auth';

describe('Route Guards', () => {
  let router: Router;
  const mockAuth = {
    isAuthenticated: () => false,
    isAdmin: () => false
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: mockAuth }
      ]
    });
    router = TestBed.inject(Router);
  });

  it('authGuard should redirect unauthenticated users to /login', () => {
    const result = TestBed.runInInjectionContext(() => authGuard({} as never, {} as never));
    expect(result).toEqual(router.createUrlTree(['/login']));
  });

  it('adminGuard should redirect non-admin users to /', () => {
    const result = TestBed.runInInjectionContext(() => adminGuard({} as never, {} as never));
    expect(result).toEqual(router.createUrlTree(['/']));
  });
});