import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { AuthService } from './auth';
import { TokenService } from './token';

describe('AuthService', () => {
  let service: AuthService;
  let tokenService: TokenService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [AuthService, TokenService, provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(AuthService);
    tokenService = TestBed.inject(TokenService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should store token and user on login', () => {
    const mockAuth = {
      userId: 1,
      fullName: 'Store Admin',
      email: 'admin@ecommerce.local',
      role: 'Admin' as const,
      token: 'jwt-123',
      expiresAtUtc: '2026-12-08T14:00:00Z'
    };

    service.login({ email: 'admin@ecommerce.local', password: 'Password123!' }).subscribe((res) => {
      expect(res.role).toBe('Admin');
      expect(res.fullName).toBe('Store Admin');
    });

    const req = httpMock.expectOne('http://localhost:5000/api/auth/login');
    expect(req.request.method).toBe('POST');
    req.flush(mockAuth);

    expect(tokenService.getToken()).toBe('jwt-123');
    expect(service.isAdmin()).toBe(true);
  });

  it('should clear token and user on logout', () => {
    tokenService.setToken('jwt-123');
    service.logout();
    expect(tokenService.hasToken()).toBe(false);
    expect(service.isAuthenticated()).toBe(false);
  });
});