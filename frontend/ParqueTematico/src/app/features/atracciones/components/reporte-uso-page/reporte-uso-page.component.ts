import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';

import { ServicioUsoAtraccionesService } from '../../services/servicio-uso-atracciones.service';
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { TablaReporteUsoComponent } from "../tabla-reporte-uso/tabla-reporte-uso.component";

@Component({
  selector: 'app-reporte-uso-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    ErrorComponent,
    TituloPageComponent,
    CargandoComponent,
    FormDateComponent,
    BotonComponent,
    TablaReporteUsoComponent
  ],
  templateUrl: './reporte-uso-page.component.html',
  styleUrl: './reporte-uso-page.component.css'
})
export class ReporteUsoPageComponent implements OnInit {
  private servicioUsoAtracciones = inject(ServicioUsoAtraccionesService);
  estaCargando = this.servicioUsoAtracciones.estaCargando;
  error = this.servicioUsoAtracciones.error;
  reporte = this.servicioUsoAtracciones.reporteUso;

  fechaInicio: Date | null = null;
  fechaFin: Date | null = null;

  ngOnInit(): void {
    this.reporte.set(null);
    this.error.set(null);
  }

  generarReporte(): void {
    this.servicioUsoAtracciones.cargarReporteUso(this.fechaInicio, this.fechaFin);
  }
}
