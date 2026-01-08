import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { VisitaRequest, VisitaResponse } from '../../../models/visita.model';
import { Atraccion } from '../../../models/atraccion.model';
import { ListaAtracciones } from '../../../models/lista-atracciones.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioVisitasService {
  private http = inject(HttpClient);
  private visitasUrl = `${environment.apiUrl}/api/visitas`;
  private atraccionesUrl = `${environment.apiUrl}/api/atracciones`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  operacionExitosa = signal(false);
  mensaje = signal<string | null>(null);

  atracciones = signal<Atraccion[]>([]);
  estaCargandoAtracciones = signal(false);
  errorAtracciones = signal<string | null>(null);

  public cargarAtracciones() {
    this.estaCargandoAtracciones.set(true);
    this.errorAtracciones.set(null);

    this.http.get<ListaAtracciones>(this.atraccionesUrl).subscribe({
      next: (response) => {
        let atracciones = response.atracciones;
        this.atracciones.set(atracciones);
        this.estaCargandoAtracciones.set(false);
      },
      error: (err) => {
        this.estaCargandoAtracciones.set(false);
        this.errorAtracciones.set('Error al cargar atracciones: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public ingresarAtraccion(request: VisitaRequest) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.operacionExitosa.set(false);

    const endpoint = `${this.visitasUrl}`;

    const body = {
      tipoIdentificador: request.esTicket ? 'Ticket' : 'Pulsera',
      identificador: request.codigoAcceso,
      idAtraccion: request.atraccionId
    };

    this.http.post<VisitaResponse>(endpoint, body).subscribe({
      next: (response) => {
        this.estaCargando.set(false);
        this.operacionExitosa.set(true);
        this.mensaje.set(response.mensaje || 'Ingreso registrado exitosamente');
        this.cargarAtracciones();
      },
      error: (err) => {
        this.estaCargando.set(false);
        this.error.set('Error al ingresar a la atracción: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public egresarAtraccion(request: VisitaRequest) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.operacionExitosa.set(false);

    const endpoint = `${this.visitasUrl}`;

    const body = {
      tipoIdentificador: request.esTicket ? 'Ticket' : 'Pulsera',
      identificador: request.codigoAcceso,
      idAtraccion: request.atraccionId
    };

    this.http.put<VisitaResponse>(endpoint, body).subscribe({
      next: (response) => {
        this.estaCargando.set(false);
        this.operacionExitosa.set(true);
        this.mensaje.set(response.mensaje || 'Egreso registrado exitosamente');
        this.cargarAtracciones();
      },
      error: (err) => {
        this.estaCargando.set(false);
        this.error.set('Error al egresar de la atracción: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public resetearEstados() {
    this.error.set(null);
    this.operacionExitosa.set(false);
    this.mensaje.set(null);
  }
}