import { Component, inject, Input, Output, EventEmitter, Signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { ServicioIncidenciasService } from '../../services/servicio-incidencias.service';
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { ServicioRolesService } from '../../../../core/services/servicio-roles.service';
import { Router } from '@angular/router';
import { Atraccion } from '../../../../models/atraccion.model';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";

@Component({
  selector: 'app-lista-incidencias',
  imports: [CommonModule, MatExpansionModule, MatIconModule, MatButtonModule, VacioMensajeComponent, ErrorComponent, CargandoComponent, ExitoComponent],
  templateUrl: './lista-incidencias.component.html',
  styleUrl: './lista-incidencias.component.css'
})
export class ListaIncidenciasComponent {
  private servicioIncidencias = inject(ServicioIncidenciasService);
  private servicioRoles = inject(ServicioRolesService);
  private router = inject(Router);

  @Input() atraccion!: Signal<Atraccion | null>;

  estaCargando = this.servicioIncidencias.estaCargando;
  error = this.servicioIncidencias.error;
  eliminacionExitosa = this.servicioIncidencias.eliminacionExitosa;

  get incidencias() {
    return this.atraccion?.()?.incidenciasActivas || [];
  }

  get atraccionId() {
    return this.atraccion?.()?.id || 0;
  }

  esOperador(): boolean {
    return this.servicioRoles.operadorLogueado();
  }

  esAdministrador(): boolean {
    return this.servicioRoles.administradorLogueado();
  }

  redirigirCrearIncidencia() {
    this.router.navigate(['/atracciones', this.atraccionId, 'crear', 'incidencia']);
  }

  redirigirCrearMantenimientoPreventivo() {
    this.router.navigate(['/atracciones', this.atraccionId, 'crear', 'mantenimiento-preventivo']);
  }

  eliminarIncidencia(id: number) {
    // eliminar incidencia de la lista (para que se vea inmediata en pantalla la eliminacion)
    const incidenciaEliminada = this.atraccion?.()?.incidenciasActivas.find(i => i.id === id);
    const index = this.atraccion?.()?.incidenciasActivas.findIndex(i => i.id === id) ?? -1;
    if (index !== -1 && this.atraccion?.()?.incidenciasActivas) {
      this.atraccion?.()?.incidenciasActivas.splice(index, 1);
    }

    // llamar al servicio para eliminar la incidencia
    this.servicioIncidencias.eliminarIncidencia(id);

    // Hacer scroll hacia arriba para que vea el mensaje
    window.scrollTo({ top: 0, behavior: 'smooth' });

    // restaurar la incidencia en caso de error
    setTimeout(() => {
      if (this.servicioIncidencias.error() && incidenciaEliminada && this.atraccion?.()?.incidenciasActivas) {
        this.atraccion?.()?.incidenciasActivas.splice(index, 0, incidenciaEliminada);
      }
    }, 1000);

    // Mostrar mensaje de exito si la eliminacion fue correcta por 4 segundos
    setTimeout(() => {
      this.servicioIncidencias.eliminacionExitosa.set(false);
    }, 4000);
  }
}