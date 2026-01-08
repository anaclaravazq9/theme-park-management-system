import { Component, effect, inject } from '@angular/core';
import { ServicioAuthService } from '../../../../core/services/servicio-auth.service';
import { Router, RouterModule } from '@angular/router';
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";

@Component({
  selector: 'app-boton-logout',
  imports: [RouterModule, BotonComponent, ErrorComponent, CargandoComponent],
  templateUrl: './boton-logout.component.html',
  styleUrl: './boton-logout.component.css'
})
export class BotonLogoutComponent {
  private servicioAuth = inject(ServicioAuthService); 
  private router = inject(Router);
  
  estaCargando = this.servicioAuth.estaCargando; 
  error = this.servicioAuth.error;

  constructor() {
      effect(() => {
        if (!this.servicioAuth.hayUsuarioLogueado()) {
        this.router.navigate(['/login']);
      }
    });
  }

  logout() {
    this.servicioAuth.logout();
  }
}