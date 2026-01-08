import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ServicioEventosService } from '../../services/servicio-eventos.service';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { ExitoComponent } from '../../../../shared/components/exito/exito.component';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { Evento } from '../../../../models/evento.model';
import { Atraccion } from '../../../../models/atraccion.model';
import { FechaHoraService } from '../../../../core/services/fecha-hora.service';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { ToggleComponent } from "../../../../shared/components/toggle/toggle.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";
import { EventoCardComponent } from "../evento-card/evento-card.component";
import { ServicioRolesService } from '../../../../core/services/servicio-roles.service';

@Component({
  selector: 'app-lista-eventos',
  imports: [CargandoComponent, ErrorComponent, ExitoComponent, CommonModule, MatExpansionModule, MatButtonModule, MatIconModule, MatSlideToggleModule, ToggleComponent, VacioMensajeComponent, EventoCardComponent],
  templateUrl: './lista-eventos.component.html',
  styleUrl: './lista-eventos.component.css'
})
export class ListaEventosComponent implements OnInit {
  private servicioEventos = inject(ServicioEventosService);
  private servicioFechaHora = inject(FechaHoraService);
  private servicioRoles = inject(ServicioRolesService);

  eventos = this.servicioEventos.eventos;
  estaCargando = this.servicioEventos.estaCargando;
  error = this.servicioEventos.error;
  eliminacionExitosa = this.servicioEventos.eliminacionExitosa;

  fechaHoraActual = this.servicioFechaHora.fechaHoraActual;

  noFinalizados: boolean = false;

  constructor() { }

  ngOnInit() {
    this.servicioFechaHora.consultarFechaHoraActual();
    this.servicioEventos.cargarEventos();
  }

  eliminarEvento(id: number) {
    this.servicioEventos.eliminarEvento(id);
    // limpiar el mensaje de éxito luego de unos segundos
    setTimeout(() => {
      this.eliminacionExitosa.set(false);
    }, 3000);
  }

  toggleFiltrado() {
    this.noFinalizados = !this.noFinalizados;
    this.servicioEventos.cargarEventos(this.noFinalizados);
  }

  obtenerAtracciones(evento: Evento): string {
    if (evento.atraccionesIncluidas == null || evento.atraccionesIncluidas.length === 0) {
      return 'No hay atracciones incluidas';
    }
    return evento.atraccionesIncluidas.map((a: Atraccion) => a.nombre).join(', ');
  }

  administradorLogueado(): boolean {
    return this.servicioRoles.administradorLogueado();
  }
}
