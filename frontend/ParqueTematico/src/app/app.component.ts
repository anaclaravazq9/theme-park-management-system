import { Component, inject } from '@angular/core';
import { NavbarComponent } from './layouts/navbar-layout/navbar.component';
import { RouterOutlet } from '@angular/router';
import { ServicioAuthService } from './core/services/servicio-auth.service';
import { ConfigButtonComponent } from './layouts/config-button/config-button.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavbarComponent, ConfigButtonComponent], 
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})

export class AppComponent {
  private servicioAuth = inject(ServicioAuthService);
  hayUsuarioLogueado = this.servicioAuth.hayUsuarioLogueado;
}
