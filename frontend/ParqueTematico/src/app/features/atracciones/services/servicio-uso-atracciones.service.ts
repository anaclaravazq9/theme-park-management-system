import { Injectable, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { AforoAtraccion } from '../../../models/aforo-atraccion.model';
import { ReporteUso } from '../../../models/reporte-uso.model';
import { ItemReporteUso } from '../../../models/item-reporte-uso.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioUsoAtraccionesService {
  private atraccionesUrl = `${environment.apiUrl}/api/atracciones`;
  private visitasUrl = `${environment.apiUrl}/api/visitas`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  aforo = signal<AforoAtraccion | null>(null);
  reporteUso = signal<ItemReporteUso[]| null>(null);

  constructor(private http: HttpClient) { }

  public cargarAforoAtraccion(atraccionId: number) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.get<AforoAtraccion>(`${this.atraccionesUrl}/${atraccionId}/aforo`).subscribe({
      next: (aforo) => {
        this.aforo.set(aforo);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        this.aforo.set(null);
        console.error(err);
        this.error.set('Error al cargar aforo de la atracción: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }

  public cargarReporteUso(fechaInicio: Date | null, fechaFin: Date | null) {
    this.estaCargando.set(true);
    this.error.set(null);

    var fechaInicioStr = '';
    var fechaFinStr = '';
    if(fechaInicio){
      fechaInicioStr = fechaInicio.toISOString().split('T')[0];
    }
    if(fechaFin){
      var fechaFinStr = fechaFin.toISOString().split('T')[0];
    }

    const url = `${this.visitasUrl}/?fechaInicio=${fechaInicioStr}&fechaFin=${fechaFinStr}`;

    this.http.get<ReporteUso>(url).subscribe({
      next: (reporte) => {
        this.reporteUso.set(reporte.reporte);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        this.reporteUso.set(null);
        console.error(err);
        this.error.set('Error al cargar reporte de uso de atracciones: ' + (err.error?.message || 'Error desconocido'));
      }
    });
  }
}
