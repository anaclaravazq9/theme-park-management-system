import { Injectable, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Recompensa } from '../../../models/recompensa.model';
import { HttpClient } from '@angular/common/http';
import { ListaRecompensas } from '../../../models/lista-recompensas.model';
import { RecompensaCreacion } from '../../../models/recompensa-creacion.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioRecompensasService {
  private recompensasUrl = `${environment.apiUrl}/api/recompensas`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  creacionExitosa = signal(false);
  recompensas = signal<Recompensa[]>([]);

  constructor(private http: HttpClient) { }

  public cargarRecompensas(disponibles: boolean = false) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<ListaRecompensas>(`${this.recompensasUrl}?disponibles=${disponibles}`).subscribe({
      next: (recompensas) => {
        this.recompensas.set(recompensas?.recompensas || []); 
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al cargar recompensas: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public crearRecompensa(recompensa: RecompensaCreacion) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.creacionExitosa.set(false);

    this.http.post<Recompensa>(this.recompensasUrl, recompensa).subscribe({
      next: (recompensaCreada) => {
        this.creacionExitosa.set(true);
        this.estaCargando.set(false);
        // Recargar la lista de recompensas
        this.cargarRecompensas();
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al crear recompensa: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}