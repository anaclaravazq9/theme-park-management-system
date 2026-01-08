import { Component, effect, inject, OnInit } from '@angular/core';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ServicioEventosService } from '../../services/servicio-eventos.service';
import { EventoCreacion } from '../../../../models/evento-creacion.model';
import { FormsModule } from '@angular/forms';
import { SelectorAtraccionesComponent } from "../selector-atracciones/selector-atracciones.component";
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";
import { FormNumberComponent } from "../../../../shared/components/form-number/form-number.component";
import { Router } from '@angular/router';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-crear-evento-form',
  standalone: true,
  imports: [ExitoComponent, ErrorComponent, CargandoComponent, BotonComponent, FormsModule, SelectorAtraccionesComponent, RouterModule, FormTextComponent, FormDateComponent, FormNumberComponent],
  templateUrl: './crear-evento-form.component.html',
  styleUrls: ['./crear-evento-form.component.css']
})
export class CrearEventoFormComponent implements OnInit {
  private servicioEventos = inject(ServicioEventosService);
  private router = inject(Router);

  redirigirEventos() {
    this.router.navigate(['/eventos']);
  }

  estaCargando = this.servicioEventos.estaCargando;
  error = this.servicioEventos.error;
  creacionExitosa = this.servicioEventos.creacionExitosa;

  evento: EventoCreacion = { nombre: '', fechaInicio: null, aforo: 0, costoAdicional: 0, atraccionesIncluidas: [] };

  constructor() {
    effect(() => {
      if (this.servicioEventos.creacionExitosa()) {
        this.resetForm();
      };
    });
  }

  ngOnInit() {
    this.error.set('');
  }

  crearEvento() {
    if (!this.evento.fechaInicio) {
      this.error.set('Error al crear evento: Fecha de inicio inválida.');
      return;
    }
    this.servicioEventos.crearEvento(this.evento);
    // mostrar mensaje de éxito solo por 4 segundos
    setTimeout(() => {
        this.servicioEventos.creacionExitosa.set(false);
      }, 4000);
  }

  resetForm() {
    this.evento = { nombre: '', fechaInicio: null, aforo: 0, costoAdicional: 0, atraccionesIncluidas: [] };
  }
}