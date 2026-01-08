import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ServicioAtraccionesService } from '../../services/servicio-atracciones.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { VacioMensajeComponent } from '../../../../shared/components/vacio-mensaje/vacio-mensaje.component';
import { TituloPageComponent } from '../../../../shared/components/titulo-page/titulo-page.component';
import { StatCardComponent } from '../stat-card/stat-card.component';
import { PorcentajeOcupacionComponent } from '../porcentaje-ocupacion/porcentaje-ocupacion.component';
import { Atraccion } from '../../../../models/atraccion.model';

@Component({
  selector: 'app-consultar-aforo',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    CargandoComponent,
    ErrorComponent,
    VacioMensajeComponent,
    TituloPageComponent,
    StatCardComponent,
    PorcentajeOcupacionComponent
  ],
  templateUrl: './consultar-aforo.component.html',
  styleUrls: ['./consultar-aforo.component.css']
})
export class ConsultarAforoComponent implements OnInit {
  private servicioAtracciones = inject(ServicioAtraccionesService);

  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;
  atracciones = this.servicioAtracciones.atracciones;
  aforo = this.servicioAtracciones.aforo;

  atraccionSeleccionada: Atraccion | null = null;

  ngOnInit() {
    this.servicioAtracciones.cargarAtracciones();
  }

  seleccionarAtraccion(atraccion: Atraccion) {
    this.atraccionSeleccionada = atraccion;
    this.servicioAtracciones.consultarAforo(atraccion.id);
  }

  volver() {
    this.atraccionSeleccionada = null;
    this.servicioAtracciones.aforo.set(null);
  }

  calcularPorcentaje(): number {
    const aforoActual = this.aforo();
    if (!aforoActual) return 0;
    const total = aforoActual.ocupados + aforoActual.libres;
    return total > 0 ? (aforoActual.ocupados / total) * 100 : 0;
  }

  calcularTotal(): number {
    const aforoActual = this.aforo();
    return aforoActual ? aforoActual.ocupados + aforoActual.libres : 0;
  }
}
