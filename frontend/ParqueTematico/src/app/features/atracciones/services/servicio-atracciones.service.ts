import { inject, Injectable, Signal, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { Atraccion } from '../../../models/atraccion.model';
import { HttpClient } from '@angular/common/http';
import { ListaAtracciones } from '../../../models/lista-atracciones.model';
import { AtraccionCreacion } from '../../../models/atraccion-creacion.model';
import { AforoAtraccion } from '../../../models/aforo-atraccion.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioAtraccionesService {
  private atraccionesUrl = `${environment.apiUrl}/api/atracciones`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  creacionExitosa = signal(false);
  edicionExitosa = signal(false);
  eliminacionExitosa = signal(false);
  atracciones = signal<Atraccion[]>([]);
  aforo = signal<AforoAtraccion | null>(null);

  constructor(private http: HttpClient) { }

  public crearAtraccion(atraccion: AtraccionCreacion) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.post<AtraccionCreacion>(this.atraccionesUrl, atraccion).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.creacionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al crear atracción: ' + (err.error.message || 'Error desconocido'));
      }
    });
  }

  public cargarAtracciones() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<ListaAtracciones>(this.atraccionesUrl).subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones.atracciones || []);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al cargar atracciones: ' + err.error.message : 'Error al cargar atracciones');
      }
    });
  }

  public eliminarAtraccion(id: number) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.delete(`${this.atraccionesUrl}/${id}`).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.atracciones.set(this.atracciones().filter(atraccion => atraccion.id !== id));
        this.eliminacionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al eliminar atracción: ' + (err.error.message || 'Error desconocido'));
      }
    });
  }

  public editarAtraccion(id: number, atraccion: AtraccionCreacion | null) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.put(`${this.atraccionesUrl}/${id}`, atraccion).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.atracciones.set(this.atracciones().filter(atraccion => atraccion.id !== id));
        this.edicionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al editar atracción: ' + (err.error.message || 'Error desconocido'));
      }
    });
  }

  public obtenerAtraccionPorId(id: number) : Signal<Atraccion | null> {
    this.estaCargando.set(true);
    this.error.set(null);

    const atraccionEncontrada = signal<Atraccion | null>(null);

    this.http.get<ListaAtracciones>(this.atraccionesUrl).subscribe({
      next: (atracciones) => {
        this.atracciones.set(atracciones.atracciones || []);
        atraccionEncontrada.set(this.atracciones().find(a => a.id === id) || null);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al cargar la atracción: ' + (err.error.message || 'Error desconocido'));
      }
    });
    return atraccionEncontrada;
  }

  public consultarAforo(idAtraccion: number) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.aforo.set(null);

    this.http.get<AforoAtraccion>(`${this.atraccionesUrl}/${idAtraccion}/aforo`).subscribe({
      next: (aforo) => {
        this.aforo.set(aforo);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al consultar aforo: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}
