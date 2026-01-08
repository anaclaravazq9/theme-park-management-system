import { Injectable, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { FechaHora } from '../../models/fecha-hora.model';

@Injectable({
  providedIn: 'root'
})
export class FechaHoraService {
  private fechaUrl = `${environment.apiUrl}/api/fecha`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  fechaHoraActual = signal<string | null>(null);
  cambioExitoso = signal(false);

  constructor(private http: HttpClient) { }

  public consultarFechaHoraActual() {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.get<FechaHora>(this.fechaUrl).subscribe({
      next: (response) => {
        this.estaCargando.set(false);
        this.fechaHoraActual.set(response.fechaHora);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al consultar fecha y hora actual: ' + (err.error.message || 'Error desconocido'));
        this.fechaHoraActual.set(null);
      }
    });
  }

  public actualizarFechaHora(nuevaFechaHora: Date | null): boolean {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.put<FechaHora>(this.fechaUrl, { fechaHora: nuevaFechaHora }).subscribe({
      next: (response) => {
        this.estaCargando.set(false);
        this.fechaHoraActual.set(response.fechaHora);
        this.cambioExitoso.set(true);
        return true;
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al actualizar fecha y hora: ' + (err.error.message || 'Error desconocido'));
      }
    });
    return false;
  }
}
