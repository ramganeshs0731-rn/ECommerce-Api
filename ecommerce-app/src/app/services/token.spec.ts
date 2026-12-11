import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { TokenService } from './token';

describe('TokenService', () => {
  let service: TokenService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [TokenService]
    });
    service = TestBed.inject(TokenService);
  });

  it('should store, retrieve, and remove token', () => {
    expect(service.hasToken()).toBe(false);
    service.setToken('sample.jwt.token');
    expect(service.getToken()).toBe('sample.jwt.token');
    expect(service.hasToken()).toBe(true);

    service.removeToken();
    expect(service.getToken()).toBeNull();
    expect(service.hasToken()).toBe(false);
  });
});