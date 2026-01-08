import { Component, inject, OnInit } from '@angular/core';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { FormDescripcionTextComponent } from "../../../../shared/components/form-descripcion-text/form-descripcion-text.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { ServicioMantenimientosPreventivosService } from '../../services/servicio-mantenimientos-preventivos.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { MantenimientoPreventivoCreacion } from '../../../../models/mantenimiento-preventivo-creacion.model';
import { FormNumberComponent } from "../../../../shared/components/form-number/form-number.component";
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-crear-mantenimiento-preventivo-form',
  imports: [ExitoComponent, BotonComponent, FormDescripcionTextComponent, ErrorComponent, CargandoComponent, FormNumberComponent, FormDateComponent, FormsModule],
  templateUrl: './crear-mantenimiento-preventivo-form.component.html',
  styleUrl: './crear-mantenimiento-preventivo-form.component.css'
})
export class CrearMantenimientoPreventivoFormComponent implements OnInit {
  private servicioMantenimientosPreventivos = inject(ServicioMantenimientosPreventivosService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  creacionExitosa = this.servicioMantenimientosPreventivos.creacionExitosa;
  error = this.servicioMantenimientosPreventivos.error;
  estaCargando = this.servicioMantenimientosPreventivos.estaCargando;

  atraccionId!: number;

  mantenimiento : MantenimientoPreventivoCreacion = {
    fechaInicio: null,
    duracion: 0,
    descripcion: ''
  };

  ngOnInit() {
    this.creacionExitosa.set(false);
    this.route.params.subscribe(params => {
      this.atraccionId = +params['id'];
      // Validar que el ID sea un número válido
      if (isNaN(this.atraccionId) || this.atraccionId <= 0) {
        this.router.navigate(['/404']);
        return;
      }
      this.error.set(null);
      this.mantenimiento = { fechaInicio: null, duracion: 0, descripcion: '' };
    });
  }

  crearMantenimientoPreventivo() {
    if(!this.mantenimiento.fechaInicio) {
      this.error.set('Error al crear el mantenimiento preventivo: Fecha de inicio inválida.');
      return;
    }
    this.servicioMantenimientosPreventivos.crearMantenimientoPreventivo(this.atraccionId, this.mantenimiento);
  }
  
  redirigirAtraccion() {
    this.router.navigate(['/atracciones', this.atraccionId]);
  }

}
