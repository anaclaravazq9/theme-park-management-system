import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';

import { ServicioVisitasService } from '../../services/servicio-visitas.service';
import { BotonComponent } from '../../../../shared/components/boton/boton.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { ToggleTipoAccesoComponent } from "../toggle-tipo-acceso/toggle-tipo-acceso.component";
import { FormatearTipoAtraccionPipe } from "../../../../shared/pipes/formatear-tipo-atraccion.pipe";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { A11yModule } from "@angular/cdk/a11y";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";

@Component({
  selector: 'app-egreso-atraccion-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
    BotonComponent,
    TituloPageComponent,
    ToggleTipoAccesoComponent,
    FormatearTipoAtraccionPipe,
    ErrorComponent,
    A11yModule,
    CargandoComponent
],
  templateUrl: './egreso-atraccion-page.component.html',
  styleUrl: './egreso-atraccion-page.component.css'
})
export class EgresoAtraccionPageComponent implements OnInit {
  public servicioVisitas = inject(ServicioVisitasService);
  private router = inject(Router);

  atraccionSeleccionada: number | null = null;
  codigoAcceso: string = '';
  esTicket: boolean = true; // true para ticket, false para pulsera

  // Acceso directo a los signals del servicio
  atracciones = this.servicioVisitas.atracciones;
  estaCargandoAtracciones = this.servicioVisitas.estaCargandoAtracciones;
  errorAtracciones = this.servicioVisitas.errorAtracciones;

  estaCargando = this.servicioVisitas.estaCargando;
  error = this.servicioVisitas.error;
  operacionExitosa = this.servicioVisitas.operacionExitosa;
  mensaje = this.servicioVisitas.mensaje;

  ngOnInit() {
    this.servicioVisitas.resetearEstados();
    this.servicioVisitas.cargarAtracciones();
  }

  onTipoAccesoChange(esTicket: boolean) {
    this.esTicket = esTicket;
    this.codigoAcceso = ''; // Limpiar el input cuando cambia el tipo
  }

  getPlaceholder(): string {
    return this.esTicket ? 'Ingresa el código QR del ticket' : 'Ingresa el GUID de la pulsera';
  }

  getInputLabel(): string {
    return this.esTicket ? 'Código QR' : 'GUID de Pulsera';
  }

  egresarAtraccion() {
    if (!this.atraccionSeleccionada) {
      this.servicioVisitas.error.set('Por favor selecciona una atracción');
      return;
    }

    if (!this.codigoAcceso.trim()) {
      this.servicioVisitas.error.set(`Por favor ingresa el ${this.esTicket ? 'código QR' : 'GUID de la pulsera'}`);
      return;
    }


    if (!this.esFormatoGuidValido(this.codigoAcceso.trim())) {
      this.servicioVisitas.error.set('Error al ingresar a la atracción: El código de acceso debe tener el formato: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx');
      return;
    }


    const request = {
      atraccionId: this.atraccionSeleccionada,
      codigoAcceso: this.codigoAcceso.trim(),
      esTicket: this.esTicket
    };

    this.servicioVisitas.egresarAtraccion(request);
  }

  private esFormatoGuidValido(guid: string): boolean {
    const guidRegex = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;
    return guidRegex.test(guid);
  }

  nuevaOperacion() {
    this.atraccionSeleccionada = null;
    this.codigoAcceso = '';
    this.esTicket = true;
    this.servicioVisitas.resetearEstados();
  }

  volverAMenu() {
    this.router.navigate(['/inicio']);
  }
}