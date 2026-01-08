import { Component, inject } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ServicioRolesService } from '../../core/services/servicio-roles.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [
    CommonModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    RouterModule
  ],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {
  private servicioRoles = inject(ServicioRolesService);

  administradorLogueado(): boolean {
    return this.servicioRoles.administradorLogueado();
  }

  operadorLogueado(): boolean {
    return this.servicioRoles.operadorLogueado();
  }

  visitanteLogueado(): boolean {
    return this.servicioRoles.visitanteLogueado();
  }
}
