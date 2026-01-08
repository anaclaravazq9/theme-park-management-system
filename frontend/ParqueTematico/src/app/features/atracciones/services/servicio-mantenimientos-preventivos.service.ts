import { Injectable, signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { MantenimientoPreventivoCreacion } from '../../../models/mantenimiento-preventivo-creacion.model';
import { MantenimientoPreventivo } from '../../../models/mantenimiento-preventivo.model';

@Injectable({
    providedIn: 'root'
})
export class ServicioMantenimientosPreventivosService {
    private mantenimientosUrl = `${environment.apiUrl}/api/mantenimientos`;

    estaCargando = signal(false);
    error = signal<string | null>(null);
    creacionExitosa = signal(false);

    constructor(private http: HttpClient) { }

    public crearMantenimientoPreventivo(atraccionId: number, mantenimiento: MantenimientoPreventivoCreacion) {
        this.estaCargando.set(true);
        this.error.set(null);
        this.http.post<MantenimientoPreventivo>(`${this.mantenimientosUrl}/${atraccionId}`, mantenimiento).subscribe({
            next: () => {
                this.estaCargando.set(false);
                this.creacionExitosa.set(true);
            },
            error: (err) => {
                this.estaCargando.set(false);
                this.creacionExitosa.set(false);
                this.error.set('Error al crear el mantenimiento preventivo: ' + (err.error.message || 'Error desconocido'));
            }
        });
    }
}
