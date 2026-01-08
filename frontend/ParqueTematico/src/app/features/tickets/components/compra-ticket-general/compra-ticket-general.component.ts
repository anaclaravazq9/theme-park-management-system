import { Component, signal, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { ServicioTicketsService } from '../../services/servicio-tickets.service';
import { BotonComponent } from '../../../../shared/components/boton/boton.component';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { CrearTicketResponse } from '../../../../models/ticket.model';
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-compra-ticket-general',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    BotonComponent,
    CargandoComponent,
    ErrorComponent,
    FormDateComponent,
    TituloPageComponent
],
  templateUrl: './compra-ticket-general.component.html',
  styleUrl: './compra-ticket-general.component.css'
})
export class CompraTicketGeneralComponent {
  private servicioTickets = inject(ServicioTicketsService);
  private router = inject(Router);

  fechaSeleccionada: Date | null = null;
  estaCargando = signal(false);
  error = signal<string | null>(null);
  compraExitosa = signal(false);
  ticketComprado = signal<CrearTicketResponse | null>(null);

  // Fecha mínima: hoy
  fechaMinima = new Date();

  comprarTicket() {
    if (!this.fechaSeleccionada) {
      this.error.set('Por favor selecciona una fecha');
      return;
    }

    this.estaCargando.set(true);
    this.error.set(null);
    this.compraExitosa.set(false);

    const fechaISO = this.fechaSeleccionada

    this.servicioTickets.comprarTicketGeneral(fechaISO).subscribe({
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

  volverATickets() {
    this.router.navigate(['/tickets']);
  }

  comprOtroTicket() {
    this.fechaSeleccionada = null;
    this.compraExitosa.set(false);
    this.ticketComprado.set(null);
    this.error.set(null);
  }
}
