import { Component, effect, inject, OnInit } from '@angular/core';
import { ServicioAtraccionesService } from '../../services/servicio-atracciones.service';
import { Router } from '@angular/router';
import { AtraccionCreacion } from '../../../../models/atraccion-creacion.model';
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { MatFormFieldModule } from "@angular/material/form-field";
import { MatSelectModule } from "@angular/material/select";
import { MatInputModule } from "@angular/material/input";
import { FormsModule } from '@angular/forms';
import { FormAtraccionComponent } from "../form-atraccion/form-atraccion.component";

@Component({
  selector: 'app-crear-atraccion-form',
  standalone: true,
  imports: [
    ErrorComponent,
    CargandoComponent,
    BotonComponent,
    ExitoComponent,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    FormsModule,
    FormAtraccionComponent
],
  templateUrl: './crear-atraccion-form.component.html',
  styleUrls: ['./crear-atraccion-form.component.css']
})
export class CrearAtraccionFormComponent implements OnInit {
  private servicioAtracciones = inject(ServicioAtraccionesService);
  private router = inject(Router);

  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;
  creacionExitosa = this.servicioAtracciones.creacionExitosa;

  atraccion: AtraccionCreacion = { nombre: '', tipoDeAtraccion: '', edadMinima: 0, capacidadMaxima: 0, descripcion: '' };

  constructor() {
    effect(() => {
      if (this.servicioAtracciones.creacionExitosa()) {
        this.resetForm();
      };
    });
  }

  crearAtraccion() {
    if(!this.atraccion.tipoDeAtraccion || this.atraccion.tipoDeAtraccion.trim() === '') {
      this.error.set('Error al crear atracción: El tipo de atracción es obligatorio.');
      return;
    }
    if(!this.atraccion.edadMinima || !this.atraccion.capacidadMaxima) {
      this.error.set('Error al crear atracción: La edad mínima y la capacidad máxima son obligatorias.');
      return;
    }
    this.servicioAtracciones.crearAtraccion(this.atraccion);
    // mostrar mensaje de éxito solo por 4 segundos
    setTimeout(() => {
      this.servicioAtracciones.creacionExitosa.set(false);
    }, 4000);
  }

  ngOnInit() {
    this.error.set('');
  }

  redirigirAtracciones() {
    this.router.navigate(['/atracciones']);
  }

  resetForm() {
    this.atraccion = { nombre: '', tipoDeAtraccion: '', edadMinima: 0, capacidadMaxima: 0, descripcion: '' };
  }
}
