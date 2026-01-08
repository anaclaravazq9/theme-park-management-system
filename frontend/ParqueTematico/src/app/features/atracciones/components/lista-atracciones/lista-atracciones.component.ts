import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { ServicioAtraccionesService } from '../../services/servicio-atracciones.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { VacioMensajeComponent } from '../../../../shared/components/vacio-mensaje/vacio-mensaje.component';
import { AtraccionCardComponent } from "../atraccion-card/atraccion-card.component";
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-lista-atracciones',
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatChipsModule,
    CargandoComponent,
    ErrorComponent,
    VacioMensajeComponent,
    AtraccionCardComponent,
    TituloPageComponent
],
  templateUrl: './lista-atracciones.component.html',
  styleUrl: './lista-atracciones.component.css'
})
export class ListaAtraccionesComponent implements OnInit {
  private servicioAtracciones = inject(ServicioAtraccionesService);

  atracciones = this.servicioAtracciones.atracciones;
  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;

  ngOnInit() {
    this.servicioAtracciones.cargarAtracciones();
  }
}
