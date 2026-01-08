import { Component, inject, OnInit, Signal, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ServicioAtraccionesService } from '../../services/servicio-atracciones.service';
import { ServicioIncidenciasService } from '../../services/servicio-incidencias.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { Atraccion } from '../../../../models/atraccion.model';
import { ServicioRolesService } from '../../../../core/services/servicio-roles.service';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { AtraccionCardComponent } from "../atraccion-card/atraccion-card.component";
import { MatButtonModule } from '@angular/material/button';
import { ListaIncidenciasComponent } from "../lista-incidencias/lista-incidencias.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";

@Component({
  selector: 'app-detalle-atraccion',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, CargandoComponent, ErrorComponent, ExitoComponent, BotonComponent, AtraccionCardComponent, MatButtonModule, ListaIncidenciasComponent, VacioMensajeComponent],
  templateUrl: './detalle-atraccion.component.html',
  styleUrl: './detalle-atraccion.component.css'
})
export class DetalleAtraccionComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private servicioAtracciones = inject(ServicioAtraccionesService);
  private servicioIncidencias = inject(ServicioIncidenciasService);
  private servicioRoles = inject(ServicioRolesService);

  atraccionId: number = 0;
  atraccion: Signal<Atraccion | null> = signal(null);
  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;

  eliminacionExitosa = this.servicioAtracciones.eliminacionExitosa;

  modoEdicion: boolean = false;

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.atraccionId = +params['id']; // Obtener el ID de la ruta
      // Validar que el ID sea un número válido
      if (isNaN(this.atraccionId) || this.atraccionId <= 0) {
        this.router.navigate(['/404']);
        return;
      }
      // Cargar la atracción correspondiente y resetear errores/estados
      this.servicioAtracciones.error.set(null);
      this.servicioIncidencias.error.set(null);
      this.eliminacionExitosa.set(false);
      this.atraccion = this.servicioAtracciones.obtenerAtraccionPorId(this.atraccionId);
    });
  }

  redirigirEdicion() {
    this.router.navigate(['/atracciones/editar', this.atraccionId]);
  }

  eliminarAtraccion() {
    this.servicioAtracciones.eliminarAtraccion(this.atraccionId);
  }

  volver() {
    this.router.navigate(['/atracciones']);
  }

  esAdministrador(): boolean {
    return this.servicioRoles.administradorLogueado();
  }
 }