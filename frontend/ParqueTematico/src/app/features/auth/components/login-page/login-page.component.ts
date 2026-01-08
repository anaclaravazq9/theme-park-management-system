import { Component } from '@angular/core';
import { LoginComponent } from '../login-form/login-form.component';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [LoginComponent],
  template: `
    <div class="login-page">
      <app-login></app-login>
    </div>
  `,
  styleUrls: ['./login-page.component.css']
})
export class LoginPageComponent {}