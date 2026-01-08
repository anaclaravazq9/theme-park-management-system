import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { HistorialPuntuacionResponse } from '../../../models/puntuacion.model';
import { RankingDiarioResponse } from '../../../models/ranking.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioPuntuacionService {
  private usuariosUrl = `${environment.apiUrl}/api/usuarios`;

  estaCargandoRanking = signal(false);
  errorRanking = signal<string | null>(null);
  ranking = signal<RankingDiarioResponse | null>(null);

  constructor(private http: HttpClient) { }

  obtenerHistorialPuntuacion(): Observable<HistorialPuntuacionResponse> {
    return this.http.get<HistorialPuntuacionResponse>(`${this.usuariosUrl}/puntos`);
  }

  obtenerRankingDiario(): void {
    console.log('Llamando al endpoint de ranking...');
    this.estaCargandoRanking.set(true);
    this.errorRanking.set(null);
    this.ranking.set(null);
    
    this.http.get<RankingDiarioResponse>(this.usuariosUrl + '/ranking').subscribe({
      next: (response) => {
        console.log('Ranking recibido:', response);
        this.estaCargandoRanking.set(false);
        this.ranking.set(response);
      },
      error: (err) => {
        console.error('Error al obtener ranking:', err);
        this.estaCargandoRanking.set(false);
        this.errorRanking.set('Error al obtener el ranking: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}