import { Component, Input, Output, EventEmitter } from '@angular/core';
import { Evento } from '../../../../models/evento.model';
import { Atraccion } from '../../../../models/atraccion.model';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { InfoItemComponent } from '../../../../shared/components/info-item/info-item.component';

@Component({
  selector: 'app-card-evento',
  standalone: true,
  imports: [MatExpansionModule, MatButtonModule, MatIconModule, CommonModule, InfoItemComponent],
  templateUrl: './evento-card.component.html',
  styleUrls: ['./evento-card.component.css']
})
export class EventoCardComponent {
  @Input() evento!: Evento;
  @Input() administrador = false;
  @Input() fechaHoraActual?: string | null;

  @Output() eliminar = new EventEmitter<number>();

  eventoFinalizado(): boolean {
    const ahora = this.fechaHoraActual ? new Date(this.fechaHoraActual) : new Date();
    const fin = new Date(this.evento.fechaFin);
    return ahora.getTime() > fin.getTime();
  }

  eventoNoComenzo(): boolean {
    const ahora = this.fechaHoraActual ? new Date(this.fechaHoraActual) : new Date();
    const inicio = new Date(this.evento.fechaInicio);
    return ahora.getTime() < inicio.getTime();
  }

  obtenerAtracciones(): string {
    if (!this.evento.atraccionesIncluidas || this.evento.atraccionesIncluidas.length === 0) {
      return 'No hay atracciones incluidas';
    }
    return this.evento.atraccionesIncluidas.map((a: Atraccion) => a.nombre).join(', ');
  }
}
