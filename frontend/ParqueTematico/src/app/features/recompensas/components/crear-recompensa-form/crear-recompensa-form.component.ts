import { Component, effect, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { ErrorComponent} from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ServicioRecompensasService } from '../../services/servicio-recompensas.service';
import { RecompensaCreacion } from '../../../../models/recompensa-creacion.model';
import { FormsModule } from '@angular/forms';
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";
import { FormNumberComponent } from "../../../../shared/components/form-number/form-number.component";
import { MembresiaSelectComponent } from "../../../../shared/components/membresia-select/membresia-select.component";
import { FormDescripcionTextComponent } from "../../../../shared/components/form-descripcion-text/form-descripcion-text.component";

@Component({
  selector: 'app-crear-recompensa-form',
  standalone: true,
  imports: [CommonModule, ExitoComponent, ErrorComponent, CargandoComponent, BotonComponent, FormsModule, FormTextComponent, FormNumberComponent, MembresiaSelectComponent, FormDescripcionTextComponent],
  templateUrl: './crear-recompensa-form.component.html',
  styleUrls: ['./crear-recompensa-form.component.css']
})
export class CrearRecompensaFormComponent {
  private servicioRecompensas = inject(ServicioRecompensasService);

  estaCargando = this.servicioRecompensas.estaCargando;
  error = this.servicioRecompensas.error;
  creacionExitosa = this.servicioRecompensas.creacionExitosa;

  recompensa: RecompensaCreacion = { 
    nombre: '', 
    descripcion: '', 
    costoPuntos: 0, 
    cantidadDisponible: 0, 
    nivelMembresiaRequerido: '' 
  };

  constructor() {
    effect(() => {
      if (this.servicioRecompensas.creacionExitosa()) {
        this.resetForm();
      };
    });
  }

  crearRecompensa() {
    this.servicioRecompensas.crearRecompensa(this.recompensa);
    // mostrar mensaje de éxito solo por 4 segundos
    setTimeout(() => {
        this.servicioRecompensas.creacionExitosa.set(false);
      }, 4000);
  }

  resetForm() {
    this.recompensa = { 
      nombre: '', 
      descripcion: '', 
      costoPuntos: 0, 
      cantidadDisponible: 0, 
      nivelMembresiaRequerido: '' 
    };
  }
}
