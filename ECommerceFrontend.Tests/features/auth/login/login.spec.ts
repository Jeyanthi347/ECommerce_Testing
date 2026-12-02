
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Login } from './login';
import { AuthService } from '../services/auth';

// Mock Authentication Service
const mockAuthService = {
  login: vi.fn()
};

describe('Login', () => {

  let component: Login;
  let fixture: ComponentFixture<Login>;
  let router: Router;

  beforeEach(async () => {

    vi.restoreAllMocks();
    vi.resetAllMocks();

    sessionStorage.clear();

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;

    router = TestBed.inject(Router);

    vi.spyOn(router, 'navigate').mockResolvedValue(true);

    vi.spyOn(window, 'alert').mockImplementation(() => {});

    vi.spyOn(console, 'error').mockImplementation(() => {});

    fixture.detectChanges();
    await fixture.whenStable();

  });

  // Test 1: Component creation
  it('should create', () => {
    expect(component).toBeTruthy();
  });

  // Test 2: Form controls
  it('should create login form with email and password controls', () => {

    expect(component.loginForm).toBeTruthy();

    expect(component.loginForm.contains('email')).toBe(true);

    expect(component.loginForm.contains('password')).toBe(true);

  });

  // Test 3: Empty email validation
  it('should mark email as invalid when it is empty', () => {

    const emailControl = component.loginForm.get('email');

    expect(emailControl?.value).toBe('');

    expect(emailControl?.hasError('required')).toBe(true);

  });

  // Test 4: Invalid email format
  it('should mark email as invalid when email format is incorrect', () => {

    const emailControl = component.loginForm.get('email');

    emailControl?.setValue('jeyanthi');

    expect(emailControl?.hasError('email')).toBe(true);

  });

  // Test 5: Valid email format
  it('should mark email as valid when email format is correct', () => {

    const emailControl = component.loginForm.get('email');

    emailControl?.setValue('customer@test.com');

    expect(emailControl?.hasError('email')).toBe(false);

    expect(emailControl?.valid).toBe(true);

  });

  // Test 6: Empty password validation
  it('should mark password as invalid when it is empty', () => {

    const passwordControl = component.loginForm.get('password');

    expect(passwordControl?.value).toBe('');

    expect(passwordControl?.hasError('required')).toBe(true);

  });

  // Test 7: Invalid form should not call AuthService
  it('should not call AuthService when login form is invalid', () => {

    component.loginForm.get('email')?.setValue('customer@test.com');

    component.loginForm.get('password')?.setValue('');

    component.onLogin();

    expect(component.loginForm.invalid).toBe(true);

    expect(mockAuthService.login).not.toHaveBeenCalled();

  });

  // Test 8: Mark all controls as touched
  it('should mark all form controls as touched when login form is invalid', () => {

    component.loginForm.get('email')?.setValue('');

    component.loginForm.get('password')?.setValue('');

    component.onLogin();

    expect(component.loginForm.get('email')?.touched).toBe(true);

    expect(component.loginForm.get('password')?.touched).toBe(true);

  });

  // Test 9: Valid login form
  it('should make login form valid when email and password are entered', () => {

    component.loginForm.get('email')?.setValue('customer@test.com');

    component.loginForm.get('password')?.setValue('Test@123');

    expect(component.loginForm.valid).toBe(true);

  });

  // Test 10: AuthService receives correct login details
  it('should call AuthService with correct login details', () => {

    const loginData = {
      email: 'customer@test.com',
      password: 'Test@123'
    };

    const mockResponse = {
      userId: 'test-user-001',
      fullName: 'Test Customer',
      email: 'customer@test.com',
      accessToken: 'fake-test-token',
      expiresAt: '2026-12-03T10:00:00',
      roles: ['Customer']
    };

    mockAuthService.login.mockReturnValue(of(mockResponse));

    component.loginForm.setValue(loginData);

    component.onLogin();

    expect(mockAuthService.login).toHaveBeenCalledWith(loginData);

  });

  // Test 11: Successful Customer login
  it('should navigate to products page after successful customer login', () => {

    const mockResponse = {
      userId: 'test-user-001',
      fullName: 'Test Customer',
      email: 'customer@test.com',
      accessToken: 'fake-test-token',
      expiresAt: '2026-12-03T10:00:00',
      roles: ['Customer']
    };

    mockAuthService.login.mockReturnValue(of(mockResponse));

    component.loginForm.setValue({
      email: 'customer@test.com',
      password: 'Test@123'
    });

    component.onLogin();

    expect(router.navigate).toHaveBeenCalledWith(['/products']);

  });

  // Test 12: Successful Admin login
  it('should navigate to admin products page after successful admin login', () => {

    const mockResponse = {
      userId: 'test-admin-001',
      fullName: 'Test Admin',
      email: 'admin@test.com',
      accessToken: 'fake-admin-token',
      expiresAt: '2026-12-03T10:00:00',
      roles: ['Admin']
    };

    mockAuthService.login.mockReturnValue(of(mockResponse));

    component.loginForm.setValue({
      email: 'admin@test.com',
      password: 'Admin@123'
    });

    component.onLogin();

    expect(router.navigate).toHaveBeenCalledWith(['/admin/products']);

  });

  // Test 13: Invalid role
  it('should clear session and navigate to login when user has invalid role', () => {

    const mockResponse = {
      userId: 'test-user-002',
      fullName: 'Test User',
      email: 'test@test.com',
      accessToken: 'fake-token',
      expiresAt: '2026-12-03T10:00:00',
      roles: []
    };

    mockAuthService.login.mockReturnValue(of(mockResponse));

    sessionStorage.setItem('accessToken', 'fake-old-token');

    component.loginForm.setValue({
      email: 'test@test.com',
      password: 'Test@123'
    });

    component.onLogin();

    expect(sessionStorage.getItem('accessToken')).toBeNull();

    expect(router.navigate).toHaveBeenCalledWith(['/login']);

  });

  // Test 14: Unauthorized error
  it('should show invalid credentials alert when error status is 401', () => {

    mockAuthService.login.mockReturnValue(
      throwError(() => ({ status: 401 }))
    );

    component.loginForm.setValue({
      email: 'customer@test.com',
      password: 'WrongPassword'
    });

    component.onLogin();

    expect(window.alert).toHaveBeenCalledWith('Invalid email or password.');

  });

  // Test 15: Other errors
  it('should show generic error alert when error status is not 401', () => {

    mockAuthService.login.mockReturnValue(
      throwError(() => ({ status: 500 }))
    );

    component.loginForm.setValue({
      email: 'customer@test.com',
      password: 'Test@123'
    });

    component.onLogin();

    expect(window.alert).toHaveBeenCalledWith(
      'Something went wrong. Please try again.'
    );

  });

});
