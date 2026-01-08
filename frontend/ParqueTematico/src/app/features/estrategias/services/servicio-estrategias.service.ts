import { Injectable, signal, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { ObtenerEstrategiasResponse, EstrategiaResponse, CambiarEstrategiaRequest } from '../../../models/estrategia.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioEstrategiasService {
  private http = inject(HttpClient);
  private estrategiasUrl = `${environment.apiUrl}/api/estrategias`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  cambioExitoso = signal(false);
  estrategias = signal<string[]>([]);
  estrategiaActiva = signal<string | null>(null);

  public cargarEstrategias() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<ObtenerEstrategiasResponse>(this.estrategiasUrl).subscribe({
      next: (response) => {
        this.estrategias.set(response.estrategias || []);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al cargar estrategias: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public obtenerEstrategiaActiva() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<ObtenerEstrategiasResponse>(`${this.estrategiasUrl}?activa=true`).subscribe({
      next: (response) => {
        const activa = response.estrategias && response.estrategias.length > 0 ? response.estrategias[0] : null;
        this.estrategiaActiva.set(activa);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al obtener estrategia activa: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public cambiarEstrategiaActiva(nombreEstrategia: string) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.cambioExitoso.set(false);

    const request: CambiarEstrategiaRequest = {
      nombreEstrategia
    };

    this.http.put<EstrategiaResponse>(this.estrategiasUrl, request).subscribe({
      next: (response) => {
        this.estrategiaActiva.set(response.estrategia);
        this.estaCargando.set(false);
        this.cambioExitoso.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al cambiar estrategia: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public resetearEstado() {
    this.error.set(null);
    this.cambioExitoso.set(false);
  }
}
