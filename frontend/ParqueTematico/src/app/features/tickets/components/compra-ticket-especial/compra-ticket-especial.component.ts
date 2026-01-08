import { Component, signal, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { ServicioTicketsService } from '../../services/servicio-tickets.service';
import { ServicioEventosService } from '../../../eventos/services/servicio-eventos.service';
import { BotonComponent } from '../../../../shared/components/boton/boton.component';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { Evento } from '../../../../models/evento.model';
import { CrearTicketResponse } from '../../../../models/ticket.model';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-compra-ticket-especial',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BotonComponent,
    CargandoComponent,
    ErrorComponent,
    TituloPageComponent
],
  templateUrl: './compra-ticket-especial.component.html',
  styleUrl: './compra-ticket-especial.component.css'
})
export class CompraTicketEspecialComponent implements OnInit {
  private servicioTickets = inject(ServicioTicketsService);
  private servicioEventos = inject(ServicioEventosService);
  private router = inject(Router);

  eventoSeleccionado: number | null = null;
  estaCargando = signal(false);
  compraExitosa = signal(false);
  ticketComprado = signal<CrearTicketResponse | null>(null);

  eventos = this.servicioEventos.eventos;
  estaCargandoEventos = this.servicioEventos.estaCargando;
  error = this.servicioEventos.error;

  ngOnInit() {
    this.cargarEventosDisponibles();
  }

  cargarEventosDisponibles() {
    this.servicioEventos.cargarEventos(true); // noFinalizados = true
  }

  comprarTicket() {
    if (!this.eventoSeleccionado) {
      this.error.set('Por favor selecciona un evento');
      return;
    }

    const eventoSeleccionado = this.obtenerEventoSeleccionado();
    if (!eventoSeleccionado) {
      this.error.set('Evento no encontrado');
      return;
    }

    this.estaCargando.set(true);
    this.compraExitosa.set(false);

    const fechaStr = String(eventoSeleccionado.fechaInicio);
    const fechaParaEnviar = new Date(fechaStr.substring(0, 10) + 'T00:00:00Z');

    this.servicioTickets.comprarTicketEspecial(fechaParaEnviar, this.eventoSeleccionado).subscribe({
      next: (ticket) => {
        this.estaCargando.set(false);
        this.compraExitosa.set(true);
        this.ticketComprado.set(ticket);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error('Error al comprar ticket:', err);
        this.error.set(err.error?.message || 'Error al comprar el ticket');
      }
    });
  }

  obtenerEventoSeleccionado(): Evento | null {
    if (!this.eventoSeleccionado) return null;
    return this.eventos().find(evento => evento.id === this.eventoSeleccionado) || null;
  }

  volverATickets() {
    this.router.navigate(['/tickets']);
    this.cargarEventosDisponibles();
  }

  comprarOtroTicket() {
    this.eventoSeleccionado = null;
    this.compraExitosa.set(false);
    this.ticketComprado.set(null);
    this.error.set(null);
  }
}
