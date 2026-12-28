import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  email = '';
  password = '';
  loading = false;
  error = '';

  fillDemo(role: 'user' | 'admin'): void {
    this.email = role === 'admin' ? 'admin@demo.com' : 'user@demo.com';
    this.password = role === 'admin' ? 'Admin@123' : 'User@123';
    this.error = '';
  }

  submit(): void {
    this.error = '';
    this.loading = true;

    this.auth.login(this.email, this.password).subscribe({
      next: () => {
        this.router.navigate(['/questions']);
      },
      error: (err) => {
        this.error =
          err?.error?.message ??
          'Login failed. Please check credentials and backend status.';

        this.loading = false;
      }
    });
  }
}