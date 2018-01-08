import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, BehaviorSubject, throwError } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { User, LoginResponse } from '../../shared/models/user.model';

/**
 * Authentication service for handling user authentication and token management
 */
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject: BehaviorSubject<User>;
  public currentUser: Observable<User>;
  private apiUrl = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) {
    const storedUser = localStorage.getItem('currentUser');
    this.currentUserSubject = new BehaviorSubject<User>(
      storedUser ? JSON.parse(storedUser) : null
    );
    this.currentUser = this.currentUserSubject.asObservable();
  }

  /**
   * Gets the current user value
   */
  public get currentUserValue(): User {
    return this.currentUserSubject.value;
  }

  /**
   * Gets the authentication token
   */
  public getToken(): string {
    return this.currentUserValue?.token;
  }

  /**
   * Checks if user is logged in
   */
  public isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) {
      return false;
    }

    // Check if token is expired
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const expiry = payload.exp * 1000; // Convert to milliseconds
      return Date.now() < expiry;
    } catch (error) {
      return false;
    }
  }

  /**
   * Checks if user has specific role
   */
  public hasRole(role: string): boolean {
    const user = this.currentUserValue;
    return user && user.roles.includes(role);
  }

  /**
   * Authenticates user with username and password
   */
  public login(username: string, password: string, rememberMe: boolean = false): Observable<User> {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/login`, { username, password }, { headers })
      .pipe(
        map(response => {
          const user: User = {
            id: response.userId,
            username: response.username,
            email: response.email,
            fullName: response.fullName,
            roles: response.roles,
            token: response.token,
            refreshToken: response.refreshToken
          };

          // Store user details and jwt token in local storage
          if (rememberMe) {
            localStorage.setItem('currentUser', JSON.stringify(user));
          } else {
            sessionStorage.setItem('currentUser', JSON.stringify(user));
          }

          this.currentUserSubject.next(user);
          return user;
        }),
        catchError(error => {
          return throwError(error);
        })
      );
  }

  /**
   * Authenticates user with Active Directory
   */
  public loginWithActiveDirectory(): Observable<User> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/ad-login`, {})
      .pipe(
        map(response => {
          const user: User = {
            id: response.userId,
            username: response.username,
            email: response.email,
            fullName: response.fullName,
            roles: response.roles,
            token: response.token,
            refreshToken: response.refreshToken
          };

          localStorage.setItem('currentUser', JSON.stringify(user));
          this.currentUserSubject.next(user);
          return user;
        }),
        catchError(error => {
          return throwError(error);
        })
      );
  }

  /**
   * Refreshes the authentication token
   */
  public refreshToken(): Observable<LoginResponse> {
    const user = this.currentUserValue;
    
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/refresh-token`, {
        token: user.token,
        refreshToken: user.refreshToken
      })
      .pipe(
        map(response => {
          user.token = response.token;
          user.refreshToken = response.refreshToken;
          
          localStorage.setItem('currentUser', JSON.stringify(user));
          this.currentUserSubject.next(user);
          
          return response;
        })
      );
  }

  /**
   * Logs out the current user
   */
  public logout(): void {
    // Remove user from storage
    localStorage.removeItem('currentUser');
    sessionStorage.removeItem('currentUser');
    
    // Notify subscribers
    this.currentUserSubject.next(null);

    // Call logout API to invalidate token on server
    this.http.post(`${this.apiUrl}/logout`, {}).subscribe();
  }

  /**
   * Checks if user is authenticated
   */
  public isAuthenticated(): Observable<boolean> {
    return this.currentUser.pipe(
      map(user => user !== null && this.isLoggedIn())
    );
  }
}
