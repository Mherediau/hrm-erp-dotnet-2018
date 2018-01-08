import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../core/auth/auth.service';
import { NotificationService } from '../../core/services/notification.service';

/**
 * Login component for user authentication
 * Handles user login with username/password and Active Directory integration
 */
@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  loginForm: FormGroup;
  loading = false;
  submitted = false;
  hidePassword = true;

  constructor(
    private formBuilder: FormBuilder,
    private router: Router,
    private authService: AuthService,
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    // Redirect to dashboard if already logged in
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/dashboard']);
    }

    // Initialize login form with validators
    this.loginForm = this.formBuilder.group({
      username: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      rememberMe: [false]
    });
  }

  /**
   * Convenience getter for easy access to form fields
   */
  get f() {
    return this.loginForm.controls;
  }

  /**
   * Handles form submission and authentication
   */
  onSubmit(): void {
    this.submitted = true;

    // Stop if form is invalid
    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;

    const { username, password, rememberMe } = this.loginForm.value;

    this.authService.login(username, password, rememberMe).subscribe(
      response => {
        this.notificationService.success('Login successful!');
        this.router.navigate(['/dashboard']);
      },
      error => {
        this.loading = false;
        this.notificationService.error(
          error.message || 'Login failed. Please check your credentials.'
        );
      }
    );
  }

  /**
   * Handles Active Directory login
   */
  loginWithAD(): void {
    this.loading = true;
    this.authService.loginWithActiveDirectory().subscribe(
      response => {
        this.notificationService.success('AD login successful!');
        this.router.navigate(['/dashboard']);
      },
      error => {
        this.loading = false;
        this.notificationService.error('AD login failed: ' + error.message);
      }
    );
  }
}
