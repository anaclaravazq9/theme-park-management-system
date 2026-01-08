import { Component, Input, inject, OnInit, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { ObtenerTicketResponse } from '../../../../models/ticket.model';
import { ServicioEventosService } from '../../../eventos/services/servicio-eventos.service';

@Component({
  selector: 'app-ticket-item',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatChipsModule],
  templateUrl: './ticket-item.component.html',
  styleUrls: ['./ticket-item.component.css']
})
export class TicketItemComponent implements OnInit {
  @Input() ticket!: ObtenerTicketResponse;
  
  private servicioEventos = inject(ServicioEventosService);
  
  nombreEvento = computed(() => {
    if (!this.ticket.eventoId) return null;
    const evento = this.servicioEventos.eventos().find(e => e.id === this.ticket.eventoId);
    return evento?.nombre || null;
  });

  ngOnInit() {
    if (this.ticket.eventoId && this.servicioEventos.eventos().length === 0) {
      this.servicioEventos.cargarEventos();
    }
  }

  get tipoTicket(): string {
    return this.ticket.eventoId ? 'Especial' : 'General';
  }

  get fechaFormateada(): string {
    return new Date(this.ticket.fecha).toLocaleDateString('es-ES', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }
}
