import {
  Component,
  ViewChild,
  ElementRef,
  ChangeDetectorRef,
  AfterViewInit,
  OnDestroy
} from '@angular/core';

import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { TimeoutError } from 'rxjs';
import { environment } from '../../../environments/environment';

declare global {
  interface Window {
    turnstile?: {
      render: (
        container: HTMLElement,
        options: {
          sitekey: string;
          callback: (token: string) => void;
          'expired-callback'?: () => void;
          'error-callback'?: () => void;
          theme?: string;
        }
      ) => string;
      remove: (widgetId: string) => void;
      reset: (widgetId: string) => void;
    };
  }
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrls: ['./login.scss']
})
export class LoginComponent implements AfterViewInit, OnDestroy {
  public loginForm: FormGroup;
  public isSubmitting = false;
  public errorMessage: string | null = null;
  public turnstileToken: string | null = null;
  public showTurnstile = false;

  public readonly turnstileSiteKey = environment.turnstileSiteKey;

  private widgetId: string | null = null;
  private destroyed = false;
  private turnstileLoadPromise: Promise<void> | null = null;

  @ViewChild('errorBanner')
  errorBanner?: ElementRef<HTMLDivElement>;

  @ViewChild('turnstileContainer')
  turnstileContainer?: ElementRef<HTMLDivElement>;

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.loginForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  public ngAfterViewInit(): void {
    // Turnstile is loaded only when the backend requests CAPTCHA verification.
  }

  public ngOnDestroy(): void {
    this.destroyed = true;

    if (this.widgetId && window.turnstile) {
      window.turnstile.remove(this.widgetId);
      this.widgetId = null;
    }
  }

  private async showTurnstileWidget(): Promise<void> {
    this.showTurnstile = true;
    this.cdr.detectChanges();

    try {
      await this.loadTurnstile();

      if (this.destroyed || !window.turnstile || !this.turnstileContainer) {
        return;
      }

      if (this.widgetId) {
        window.turnstile.reset(this.widgetId);
        return;
      }

      this.widgetId = window.turnstile.render(
        this.turnstileContainer.nativeElement,
        {
          sitekey: this.turnstileSiteKey,
          theme: 'auto',

          callback: (token: string) => {
            this.turnstileToken = token;
            this.errorMessage = null;
            this.cdr.detectChanges();
          },

          'expired-callback': () => {
            this.turnstileToken = null;
            this.cdr.detectChanges();
          },

          'error-callback': () => {
            this.turnstileToken = null;
            this.errorMessage =
              'CAPTCHA verification failed. Please try again.';
            this.cdr.detectChanges();
          }
        }
      );
    } catch {
      this.errorMessage =
        'Unable to load CAPTCHA verification. Please try again.';
      this.cdr.detectChanges();
    }
  }

  private loadTurnstile(): Promise<void> {
    if (window.turnstile) {
      return Promise.resolve();
    }

    if (this.turnstileLoadPromise) {
      return this.turnstileLoadPromise;
    }

    this.turnstileLoadPromise = new Promise<void>((resolve, reject) => {
      const existingScript = document.querySelector<HTMLScriptElement>(
        'script[src*="challenges.cloudflare.com/turnstile"]'
      );

      const script = existingScript ?? document.createElement('script');

      const onLoad = () => {
        if (window.turnstile) {
          resolve();
        } else {
          reject(new Error('Turnstile API is unavailable.'));
        }
      };

      const onError = () => {
        reject(new Error('Unable to load Turnstile.'));
      };

      script.addEventListener('load', onLoad, { once: true });
      script.addEventListener('error', onError, { once: true });

      if (!existingScript) {
        script.src =
          'https://challenges.cloudflare.com/turnstile/v0/api.js?render=explicit';
        script.async = true;
        script.defer = true;
        document.head.appendChild(script);
      }
    }).catch(error => {
      this.turnstileLoadPromise = null;
      throw error;
    });

    return this.turnstileLoadPromise;
  }

  public onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = null;

    const { email, password } = this.loginForm.value;

    this.authService.login({
      email,
      password,
      ...(this.turnstileToken
        ? { captchaToken: this.turnstileToken }
        : {})
    }).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.router.navigate(['/dashboard']);
      },

      error: (err: unknown) => {
        this.isSubmitting = false;

        if (err instanceof TimeoutError) {
          this.errorMessage =
            'The server took too long to respond. Please check your connection and try again.';
        } else if (err instanceof HttpErrorResponse && err.status === 428) {
          this.turnstileToken = null;
          void this.showTurnstileWidget();
        } else if (err instanceof HttpErrorResponse && err.status === 429) {
          this.errorMessage =
            'Too many login attempts. Please wait one minute before trying again.';
          this.resetTurnstile();
        } else {
          const httpError = err as {
            error?: { detail?: string };
          };

          this.errorMessage =
            httpError?.error?.detail ||
            'Invalid email or password. Please try again.';

          this.resetTurnstile();
        }

        this.cdr.detectChanges();
      }
    });
  }

  private resetTurnstile(): void {
    this.turnstileToken = null;

    if (this.widgetId && window.turnstile) {
      window.turnstile.reset(this.widgetId);
    }
  }
}