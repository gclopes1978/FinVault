import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { of, throwError, TimeoutError } from 'rxjs';

import { LoginComponent } from './login';
import { AuthService } from '../../services/auth.service';

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let authServiceStub: { login: jest.Mock };
  let routerStub: { navigate: jest.Mock };

  const validCredentials = {
    email: 'user@example.com',
    password: 'secret123'
  };

  const successfulResponse = {
    accessToken: 'fake-jwt-token',
    expiration: '2026-01-01T00:00:00Z'
  };

  beforeEach(async () => {
    authServiceStub = {
      login: jest.fn()
    };

    routerStub = {
      navigate: jest.fn()
    };

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        { provide: AuthService, useValue: authServiceStub },
        { provide: Router, useValue: routerStub },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { data: {} } }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    // Avoid leaking the stubbed Turnstile API between tests.
    delete (window as unknown as Record<string, unknown>)['turnstile'];
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('Form validation', () => {
    it('should mark the form as touched and skip submission when invalid', () => {
      component.onSubmit();

      expect(authServiceStub.login).not.toHaveBeenCalled();
      expect(component.loginForm.touched).toBe(true);
    });
  });

  describe('Successful login', () => {
    beforeEach(() => {
      authServiceStub.login.mockReturnValue(of(successfulResponse));
    });

    it('should navigate to the dashboard', () => {
      component.loginForm.setValue(validCredentials);

      component.onSubmit();

      expect(authServiceStub.login).toHaveBeenCalledWith(validCredentials);
      expect(routerStub.navigate).toHaveBeenCalledWith(['/dashboard']);
      expect(component.isSubmitting).toBe(false);
    });

    it('should send the CAPTCHA token when one is available', () => {
      component.loginForm.setValue(validCredentials);
      component.turnstileToken = 'solved-token';

      component.onSubmit();

      expect(authServiceStub.login).toHaveBeenCalledWith({
        ...validCredentials,
        captchaToken: 'solved-token'
      });
    });
  });

  describe('Failed login', () => {
    it('should surface the backend detail message when credentials are rejected', () => {
      authServiceStub.login.mockReturnValue(
        throwError(() => ({
          error: { detail: 'Invalid username or password' }
        }))
      );

      component.loginForm.setValue({
        ...validCredentials,
        password: 'wrongpass'
      });

      component.onSubmit();

      expect(component.errorMessage).toBe('Invalid username or password');
      expect(component.isSubmitting).toBe(false);
      expect(routerStub.navigate).not.toHaveBeenCalled();
    });

    it('should show a generic message when the error has no detail', () => {
      authServiceStub.login.mockReturnValue(
        throwError(() => new Error('network down'))
      );

      component.loginForm.setValue({
        ...validCredentials,
        password: 'wrongpass'
      });

      component.onSubmit();

      expect(component.errorMessage).toBe(
        'Invalid email or password. Please try again.'
      );
      expect(component.isSubmitting).toBe(false);
      expect(routerStub.navigate).not.toHaveBeenCalled();
    });

    it('should reset the submit button and show a timeout message when the request stalls', () => {
      authServiceStub.login.mockReturnValue(
        throwError(() => new TimeoutError())
      );

      component.loginForm.setValue(validCredentials);

      component.onSubmit();

      expect(component.errorMessage).toBe(
        'The server took too long to respond. Please check your connection and try again.'
      );
      expect(component.isSubmitting).toBe(false);
      expect(routerStub.navigate).not.toHaveBeenCalled();
    });

    it('should discard the single-use CAPTCHA token after a failed login', () => {
      authServiceStub.login.mockReturnValue(
        throwError(() => new HttpErrorResponse({ status: 401 }))
      );

      component.loginForm.setValue({
        ...validCredentials,
        password: 'wrongpass'
      });

      component.turnstileToken = 'solved-token';

      component.onSubmit();

      expect(component.turnstileToken).toBeNull();
    });
  });

  describe('Turnstile CAPTCHA', () => {
    it('should show the CAPTCHA widget when the backend answers 428', async () => {
      const render = jest.fn().mockReturnValue('widget-1');
      const remove = jest.fn();
      const reset = jest.fn();

      (window as unknown as Record<string, unknown>)['turnstile'] = {
        render,
        remove,
        reset
      };

      fixture.detectChanges();

      authServiceStub.login.mockReturnValue(
        throwError(() => new HttpErrorResponse({ status: 428 }))
      );

      component.loginForm.setValue(validCredentials);

      component.onSubmit();

      await fixture.whenStable();

      expect(component.showTurnstile).toBe(true);
      expect(component.turnstileToken).toBeNull();
      expect(render).toHaveBeenCalled();
      expect(component.isSubmitting).toBe(false);
    });
  });

  describe('Rate limiting', () => {
    it('should show the rate limit message when the backend answers 429', () => {
      authServiceStub.login.mockReturnValue(
        throwError(() => new HttpErrorResponse({ status: 429 }))
      );

      component.loginForm.setValue(validCredentials);

      component.onSubmit();

      expect(component.errorMessage).toBe(
        'Too many login attempts. Please wait one minute before trying again.'
      );
      expect(component.isSubmitting).toBe(false);
    });
  });
});