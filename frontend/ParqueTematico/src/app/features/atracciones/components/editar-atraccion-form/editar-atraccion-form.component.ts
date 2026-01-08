import { Component, effect, inject, OnInit, signal, Signal } from '@angular/core';
import { ServicioAtraccionesService } from '../../services/servicio-atracciones.service';
import { ActivatedRoute, Router } from '@angular/router';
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
import { Atraccion } from '../../../../models/atraccion.model';

@Component({
  selector: 'app-editar-atraccion-form',
  standalone: true,
  imports: [ErrorComponent, CargandoComponent, BotonComponent, ExitoComponent, MatFormFieldModule, MatSelectModule, MatInputModule, FormsModule, FormAtraccionComponent],
  templateUrl: './editar-atraccion-form.component.html',
  styleUrls: ['./editar-atraccion-form.component.css']
})

export class EditarAtraccionFormComponent implements OnInit {
  private servicioAtracciones = inject(ServicioAtraccionesService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  atraccionId: number = 0;
  estaCargando = this.servicioAtracciones.estaCargando;
  error = this.servicioAtracciones.error;
  edicionExitosa = this.servicioAtracciones.edicionExitosa;

  atraccion: Signal<Atraccion | null> = signal(null);
  atraccionEditada: AtraccionCreacion = { nombre: '', tipoDeAtraccion: '', edadMinima: 0, capacidadMaxima: 0, descripcion: '' };

  constructor() {
    // Effect para cargar los datos cuando atraccion cambie
    effect(() => {
      this.atraccionEditada = { nombre: this.atraccion()!.nombre, tipoDeAtraccion: this.atraccion()!.tipoDeAtraccion, edadMinima: this.atraccion()!.edadMinima, capacidadMaxima: this.atraccion()!.capacidadMaxima, descripcion: this.atraccion()!.descripcion };
    });
  }

  ngOnInit() {
    this.edicionExitosa.set(false);
    this.route.params.subscribe(params => {
      this.atraccionId = +params['id'];
      // Validar que el ID sea un número válido
      if (isNaN(this.atraccionId) || this.atraccionId <= 0) {
        this.router.navigate(['/404']);
        return;
      }
      this.atraccion = this.servicioAtracciones.obtenerAtraccionPorId(this.atraccionId);
      this.servicioAtracciones.error.set(null);
    });
  }

  editarAtraccion() {
    if (!this.atraccionEditada.tipoDeAtraccion || this.atraccionEditada.tipoDeAtraccion.trim() === '') {
      this.error.set('Error al editar atracción: El tipo de atracción es obligatorio.');
      return;
    }
    if (!this.atraccionEditada.edadMinima || !this.atraccionEditada.capacidadMaxima) {
      this.error.set('Error al editar atracción: La edad mínima y la capacidad máxima son obligatorias.');
      return;
    }
    this.servicioAtracciones.editarAtraccion(this.atraccionId, this.atraccionEditada);
    this.atraccion = this.servicioAtracciones.obtenerAtraccionPorId(this.atraccionId);
  }

  redirigirAtraccion() {
    this.router.navigate(['/atracciones', this.atraccionId]);
  }

  resetForm() {
    this.atraccionEditada = { nombre: this.atraccion()!.nombre, tipoDeAtraccion: this.atraccion()!.tipoDeAtraccion, edadMinima: this.atraccion()!.edadMinima, capacidadMaxima: this.atraccion()!.capacidadMaxima, descripcion: this.atraccion()!.descripcion };
  }
}