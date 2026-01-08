import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ObtenerTicketResponse } from '../../../../models/ticket.model';
import { TicketItemComponent } from '../ticket-item/ticket-item.component';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { ServicioTicketsService } from '../../services/servicio-tickets.service';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";

@Component({
  selector: 'app-todos-tickets-page',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    TicketItemComponent,
    CargandoComponent,
    ErrorComponent,
    TituloPageComponent,
    VacioMensajeComponent
],
  templateUrl: './todos-tickets-page.component.html',
  styleUrls: ['./todos-tickets-page.component.css']
})
export class TodosTicketsPageComponent implements OnInit {
  private servicioTickets = inject(ServicioTicketsService);

  tickets: ObtenerTicketResponse[] = [];
  estaCargando = signal(false);
  error = signal<string | null>(null);

  ngOnInit() {
    this.cargarTodosLosTickets();
  }

  cargarTodosLosTickets() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.servicioTickets.obtenerTickets(false).subscribe({
      next: (response) => {
        this.tickets = response.tickets;
        this.estaCargando.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Error al obtener tickets: ' + (err.error?.message || 'Error desconocido'));
        this.estaCargando.set(false);
      }
    });
  }

  trackByTicketId(index: number, ticket: ObtenerTicketResponse): number {
    return ticket.id;
  }
}
