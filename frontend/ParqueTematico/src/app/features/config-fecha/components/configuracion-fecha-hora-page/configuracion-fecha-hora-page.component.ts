import { Component, inject, OnInit, effect } from '@angular/core';
import { FechaHoraService } from '../../../../core/services/fecha-hora.service';
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";
import { MatCard, MatCardHeader, MatCardTitle, MatCardContent } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { Router } from '@angular/router';
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";

@Component({
  selector: 'app-configuracion-fecha-hora-page',
  imports: [CargandoComponent, ErrorComponent, MatFormFieldModule, CommonModule, FormsModule, MatCard, MatCardHeader, MatCardTitle, MatCardContent, MatIcon, MatInputModule, MatButtonModule, MatIconModule, MatChipsModule, ExitoComponent, BotonComponent, FormDateComponent],
  templateUrl: './configuracion-fecha-hora-page.component.html',
  styleUrls: ['./configuracion-fecha-hora-page.component.css']
})
export class ConfiguracionFechaHoraPageComponent implements OnInit {
  private fechaHoraService = inject(FechaHoraService);
  private router = inject(Router);

  fechaHoraActual = this.fechaHoraService.fechaHoraActual;
  estaCargando = this.fechaHoraService.estaCargando;
  error = this.fechaHoraService.error;
  cambioExitoso = this.fechaHoraService.cambioExitoso;

  fechaHoraNueva: Date | null = null;

  constructor() {
    // Resetear el formulario cuando el cambio sea exitoso
    effect(() => {
      if (this.cambioExitoso()) {
        this.fechaHoraNueva = null;
        // Ocultar mensaje de éxito después de 4 segundos
        setTimeout(() => {
          this.fechaHoraService.cambioExitoso.set(false);
        }, 4000);
      }
    });
  }

  ngOnInit(): void {
    this.fechaHoraService.consultarFechaHoraActual();
  }

  actualizarFechaHora() {
    // Limpiar error anterior
    this.error.set(null);
    
    if (!this.fechaHoraNueva) {
      this.error.set("Error al actualizar fecha y hora actual: fecha inválida");
      return;
    }
    this.fechaHoraService.actualizarFechaHora(this.fechaHoraNueva);
  }

  redirigirInicio() {
    this.router.navigate(['/inicio']);
  }
}