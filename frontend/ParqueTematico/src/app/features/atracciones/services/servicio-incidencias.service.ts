import { inject, Injectable, Signal, signal } from '@angular/core';
import { Atraccion } from '../../../models/atraccion.model';
import { FechaHoraService } from '../../../core/services/fecha-hora.service';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Incidencia } from '../../../models/incidencia.model';
import { IncidenciaCreacion } from '../../../models/incidencia-creacion.model';

@Injectable({
    providedIn: 'root'
})
export class ServicioIncidenciasService {
    private servicioFechaHora = inject(FechaHoraService);
    private incidenciasUrl = `${environment.apiUrl}/api/incidencias`;

    estaCargando = signal(false);
    error = signal<string | null>(null);
    creacionExitosa = signal(false);
    eliminacionExitosa = signal(false);

    constructor(private http: HttpClient) { }

    public crearIncidencia(atraccionId: number, incidencia: IncidenciaCreacion) {
        this.estaCargando.set(true);
        this.error.set(null);
        this.http.post<Incidencia>(`${this.incidenciasUrl}/${atraccionId}`, incidencia).subscribe({
            next: () => {
                this.estaCargando.set(false);
                this.creacionExitosa.set(true);
            },
            error: (err) => {
                this.estaCargando.set(false);
                this.creacionExitosa.set(false);
                this.error.set('Error al crear la incidencia: ' + (err.error.message || 'Error desconocido'));
            }
        });
    }

    public eliminarIncidencia(incidenciaId: number) {
        this.estaCargando.set(true);
        this.error.set(null);
        this.http.delete(`${this.incidenciasUrl}/${incidenciaId}`).subscribe({
            next: () => {
                this.estaCargando.set(false);
                this.eliminacionExitosa.set(true);
            },
            error: (err) => {
                this.estaCargando.set(false);
                this.eliminacionExitosa.set(false);
                this.error.set('Error al eliminar la incidencia: ' + (err.error.message || 'Error desconocido'));
            }
        });
    }

    public hayIncidenciasActivas(atraccion: Atraccion): boolean {
        const fechaActual = new Date(this.servicioFechaHora.fechaHoraActual()!);
        const incidencias = atraccion.incidenciasActivas.some(i => i.fechaFin === null);
        const mantenimientos = atraccion.incidenciasActivas.some(i => i.fechaFin != null && fechaActual! >= new Date(i.fecha!) && fechaActual! <= new Date(i.fechaFin!));
        return incidencias || mantenimientos;
    }
}
