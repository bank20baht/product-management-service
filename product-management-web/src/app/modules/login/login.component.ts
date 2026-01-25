import { AuthenticationService } from '@/services';
import {
  AuthenticationRequestBody,
  ButtonComponent,
  FormFieldConfig,
  FormsBuilderComponent,
} from '@/shared';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'pmw-login',
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  username = '';
  password = '';
  authService = inject(AuthenticationService);
  router = inject(Router);
  onLogin() {
    this.authService
      .login({
        username: this.username,
        password: this.password,
      })
      .subscribe({
        next: () => {
          // จะ redirect หรือทำอะไรก็แล้วแต่
          this.router.navigate(['/']);
        },
        error: (err) => {
          console.error(err);
        },
      });
  }
}
