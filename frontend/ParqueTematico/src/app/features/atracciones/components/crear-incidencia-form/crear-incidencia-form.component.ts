import { Component, inject } from '@angular/core';
import { ServicioIncidenciasService } from '../../services/servicio-incidencias.service';
import { ActivatedRoute, Router } from '@angular/router';
import { IncidenciaCreacion } from '../../../../models/incidencia-creacion.model';
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";
import { FormDescripcionTextComponent } from "../../../../shared/components/form-descripcion-text/form-descripcion-text.component";
import { FechaHoraService } from '../../../../core/services/fecha-hora.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-crear-incidencia-form',
  standalone: true,
  imports: [BotonComponent, ExitoComponent, ErrorComponent, CargandoComponent, FormTextComponent, FormDescripcionTextComponent, FormsModule],
  templateUrl: './crear-incidencia-form.component.html',
  styleUrl: './crear-incidencia-form.component.css'
})
export class CrearIncidenciaFormComponent {
  private servicioIncidencias = inject(ServicioIncidenciasService);
  private servicioFechaHora = inject(FechaHoraService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  atraccionId!: number;
  creacionExitosa = this.servicioIncidencias.creacionExitosa;
  error = this.servicioIncidencias.error;
  estaCargando = this.servicioIncidencias.estaCargando;
  incidencia!: IncidenciaCreacion;

  ngOnInit() {
    this.servicioFechaHora.consultarFechaHoraActual();
    this.creacionExitosa.set(false);
    this.route.params.subscribe(params => {
      this.atraccionId = +params['id'];
      // Validar que el ID sea un número válido
      if (isNaN(this.atraccionId) || this.atraccionId <= 0) {
        this.router.navigate(['/404']);
        return;
      }
      this.servicioIncidencias.error.set(null);
      this.incidencia = { nombre: '', descripcion: '', fecha: null };
    });
  }

  crearIncidencia() {
    this.incidencia.fecha = this.servicioFechaHora.fechaHoraActual();
    if (!this.incidencia.fecha) {
      this.error.set('Error al crear la incidencia: No se pudo obtener la fecha actual.');
      return;
    }
    this.servicioIncidencias.crearIncidencia(this.atraccionId, this.incidencia);
  }

  redirigirAtraccion() {
    this.router.navigate(['/atracciones', this.atraccionId]);
  }
}
