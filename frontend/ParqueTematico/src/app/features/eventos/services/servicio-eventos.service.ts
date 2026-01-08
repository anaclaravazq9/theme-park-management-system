import { Injectable, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { EventoCreacion } from '../../../models/evento-creacion.model';
import { Evento } from '../../../models/evento.model';
import { HttpClient } from '@angular/common/http';
import { ListaEventos } from '../../../models/lista-eventos.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioEventosService {
  private eventosUrl = `${environment.apiUrl}/api/eventos`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  creacionExitosa = signal(false);
  eliminacionExitosa = signal(false);
  eventos = signal<Evento[]>([]);

  constructor(private http: HttpClient) { }

  public crearEvento(evento: EventoCreacion) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.post<Evento>(this.eventosUrl, evento).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.creacionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al crear evento: ' + err.error.message : 'Error al crear evento');
      }
    });
  }

  public cargarEventos(noFinalizados: boolean = false) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<ListaEventos>(`${this.eventosUrl}?noFinalizados=${noFinalizados}`).subscribe({
      next: (eventos) => {
        this.eventos.set(eventos.eventosEspeciales || []); 
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al cargar eventos: ' + err.error.message : 'Error al cargar eventos');
      }
    });
  }

  public eliminarEvento(id: number) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.delete(`${this.eventosUrl}/${id}`).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.eventos.set(this.eventos().filter(evento => evento.id !== id));
        this.eliminacionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al eliminar evento: ' + err.error.message : 'Error al eliminar evento');
      }
    });
  }
}
