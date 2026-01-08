import { Component, inject, Input, OnInit } from '@angular/core';
import { MatCard, MatCardHeader, MatCardTitle, MatCardSubtitle, MatCardContent, MatCardActions } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";
import { MatChip } from "@angular/material/chips";
import { Atraccion } from '../../../../models/atraccion.model';
import { ServicioRolesService } from '../../../../core/services/servicio-roles.service';
import { Router } from '@angular/router';
import { ServicioIncidenciasService } from '../../services/servicio-incidencias.service';
import { FormatearTipoAtraccionPipe } from '../../../../shared/pipes/formatear-tipo-atraccion.pipe';
import { FechaHoraService } from '../../../../core/services/fecha-hora.service';

@Component({
  selector: 'app-atraccion-card',
  imports: [MatCard, MatCardHeader, MatIcon, MatCardTitle, MatCardSubtitle, MatCardContent, MatChip, MatCardActions, FormatearTipoAtraccionPipe],
  templateUrl: './atraccion-card.component.html',
  styleUrl: './atraccion-card.component.css'
})
export class AtraccionCardComponent implements OnInit {
  @Input() atraccion!: Atraccion;
  @Input() mostrarDetalleBoton: boolean = true;
  @Input() mostrarIncidenciasWarning: boolean = true;


  private servicioRoles = inject(ServicioRolesService);
  private servicioIncidencias = inject(ServicioIncidenciasService);
  private servicioFechaHora = inject(FechaHoraService);
  private router = inject(Router);

  ngOnInit(): void {
    this.servicioFechaHora.consultarFechaHoraActual();
  }

  verDetalle(atraccion: Atraccion) {
    this.router.navigate(['/atracciones', atraccion.id]);
  }

  obtenerIconoTipo(tipo: string): string {
    const iconos: { [key: string]: string } = {
      'MontanaRusa': 'attractions',
      'Espectaculo': 'theater_comedy',
      'Simulador': 'festival',
      'ZonaInteractiva': 'blur_on',
    };
    return iconos[tipo] || 'attractions';
  }

  esAdministrador(): boolean {
    return this.servicioRoles.administradorLogueado();
  }

  tieneIncidenciasActivas(): boolean {
    return this.servicioIncidencias.hayIncidenciasActivas(this.atraccion);
  }
}
