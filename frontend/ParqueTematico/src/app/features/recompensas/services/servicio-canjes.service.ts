import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Canje } from '../../../models/canje.model';
import { CanjeCreacion } from '../../../models/canje-creacion.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioCanjesService {
  private canjesUrl = `${environment.apiUrl}/api/canjes`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  canjeExitoso = signal(false);
  canjes = signal<Canje[]>([]);

  constructor(private http: HttpClient) { }

  public canjearRecompensa(canje: CanjeCreacion) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.canjeExitoso.set(false);

    this.http.post<Canje>(this.canjesUrl, canje).subscribe({
      next: (canjeCreado) => {
        this.canjeExitoso.set(true);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al canjear recompensa: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public cargarCanjes() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<{ canjes: Canje[] }>(this.canjesUrl).subscribe({
      next: (response) => {
        this.canjes.set(response.canjes || []);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al cargar canjes: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}
