import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ServicioRecompensasService } from '../../services/servicio-recompensas.service';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { RecompensaCardComponent } from "../recompensa-card/recompensa-card.component";

@Component({
  selector: 'app-lista-recompensas',
  imports: [CommonModule, MatExpansionModule, MatButtonModule, MatIconModule, MatSlideToggleModule, CargandoComponent, ErrorComponent, RecompensaCardComponent],
  templateUrl: './lista-recompensas.component.html',
  styleUrl: './lista-recompensas.component.css'
})

export class ListaRecompensasComponent {
  private servicioRecompensas = inject(ServicioRecompensasService);

  estaCargando = this.servicioRecompensas.estaCargando;
  recompensas = this.servicioRecompensas.recompensas;
  error = this.servicioRecompensas.error;

constructor() { }

  ngOnInit() {
    this.servicioRecompensas.cargarRecompensas();
  }

}
