import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest, UserRole } from '../models/auth';
import { TokenService } from './token';

const USER_KEY = 'ecommerce_auth_user';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);
  private readonly apiUrl = 'http://localhost:5000/api/auth';

  private readonly userSubject = new BehaviorSubject<AuthResponse | null>(this.readStoredUser());
  readonly currentUser$ = this.userSubject.asObservable();

  register(payload: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, payload).pipe(
      tap((res) => this.persistSession(res))
    );
  }

  login(payload: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, payload).pipe(
      tap((res) => this.persistSession(res))
    );
  }

  logout(): void {
    this.tokenService.removeToken();
    localStorage.removeItem(USER_KEY);
    this.userSubject.next(null);
  }

  isAuthenticated(): boolean {
    return this.tokenService.hasToken() && this.userSubject.value !== null;
  }

  getRole(): UserRole | null {
    return this.userSubject.value?.role ?? null;
  }

  isAdmin(): boolean {
    return this.getRole() === 'Admin';
  }

  private persistSession(res: AuthResponse): void {
    this.tokenService.setToken(res.token);
    localStorage.setItem(USER_KEY, JSON.stringify(res));
    this.userSubject.next(res);
  }

  private readStoredUser(): AuthResponse | null {
    const raw = localStorage.getItem(USER_KEY);
    if (!raw || !this.tokenService.hasToken()) {
      return null;
    }
    try {
      return JSON.parse(raw) as AuthResponse;
    } catch {
      return null;
    }
  }
}