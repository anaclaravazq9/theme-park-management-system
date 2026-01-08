import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ObtenerTicketsResponse, CrearTicketRequest, CrearTicketResponse } from '../../../models/ticket.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioTicketsService {
  private ticketsUrl = `${environment.apiUrl}/api/tickets`;

  constructor(private http: HttpClient) { }

  obtenerTicketsVigentes(): Observable<ObtenerTicketsResponse> {
    return this.http.get<ObtenerTicketsResponse>(`${this.ticketsUrl}?vigente=true`);
  }

  obtenerTickets(vigentes: boolean = false): Observable<ObtenerTicketsResponse> {
    const url = vigentes ? `${this.ticketsUrl}?vigente=true` : this.ticketsUrl;
    return this.http.get<ObtenerTicketsResponse>(url);
  }

  comprarTicketGeneral(fecha: Date): Observable<CrearTicketResponse> {
    const request: CrearTicketRequest = {
      tipoTicket: 'General',
      fecha
    };
    return this.http.post<CrearTicketResponse>(this.ticketsUrl, request);
  }

  comprarTicketEspecial(fecha: Date, eventoId: number): Observable<CrearTicketResponse> {
    const request: CrearTicketRequest = {
      tipoTicket: 'Especial',
      fecha,
      eventoId
    };
    return this.http.post<CrearTicketResponse>(this.ticketsUrl, request);
  }
}
