import { Component, inject, OnInit, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatRadioModule } from '@angular/material/radio';
import { FormsModule } from '@angular/forms';
import { ServicioRecompensasService } from '../../services/servicio-recompensas.service';
import { ServicioCanjesService } from '../../services/servicio-canjes.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { ExitoComponent } from '../../../../shared/components/exito/exito.component';
import { BotonComponent } from '../../../../shared/components/boton/boton.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";
import { MatIcon } from "@angular/material/icon";
import { FormatearMembresiaPipe } from '../../../../shared/pipes/formatear-membresia.pipe';

@Component({
  selector: 'app-canjear-recompensa',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatRadioModule, FormsModule, CargandoComponent, ErrorComponent, ExitoComponent, BotonComponent, TituloPageComponent, VacioMensajeComponent, MatIcon, FormatearMembresiaPipe],
  templateUrl: './canjear-recompensa.component.html',
  styleUrls: ['./canjear-recompensa.component.css']
})
export class CanjearRecompensaComponent implements OnInit {
  private servicioRecompensas = inject(ServicioRecompensasService);
  private servicioCanjes = inject(ServicioCanjesService);

  estaCargando = this.servicioRecompensas.estaCargando;
  error = this.servicioRecompensas.error;
  recompensas = this.servicioRecompensas.recompensas;

  estaCargandoCanje = this.servicioCanjes.estaCargando;
  errorCanje = this.servicioCanjes.error;
  canjeExitoso = this.servicioCanjes.canjeExitoso;

  recompensaSeleccionada: number | null = null;
  private estaProcesandoCanje = false;

  constructor() {
    effect(() => {
      if (this.servicioCanjes.canjeExitoso()) {
        this.recompensaSeleccionada = null;
        this.estaProcesandoCanje = false;
        // Recargar las recompensas para actualizar cantidades
        this.servicioRecompensas.cargarRecompensas(true);
      }
      // Scroll arriba para mostrar el error
      if (this.servicioCanjes.error()) {
        this.estaProcesandoCanje = false;
        window.scrollTo({ top: 0, behavior: 'smooth' });
      }
    });
  }

  ngOnInit() {
    // limpiar estados previos
    this.servicioCanjes.error.set(null);
    this.servicioCanjes.canjeExitoso.set(false);
    this.recompensaSeleccionada = null;
    // Cargar solo recompensas disponibles
    this.servicioRecompensas.cargarRecompensas(true);
  }

  canjear() {
    if (!this.recompensaSeleccionada) {
      this.servicioCanjes.error.set('Debes seleccionar una recompensa');
      return;
    }

    if (this.estaProcesandoCanje) { // Prevenir múltiples llamadas con un click
      return;
    }
    this.estaProcesandoCanje = true;

    this.servicioCanjes.canjearRecompensa({ idRecompensa: this.recompensaSeleccionada });

    setTimeout(() => {
      this.servicioCanjes.canjeExitoso.set(false);
    }, 4000);
  }
}
