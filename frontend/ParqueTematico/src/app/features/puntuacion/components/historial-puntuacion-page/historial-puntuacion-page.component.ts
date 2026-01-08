import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RegistroPuntuacion } from '../../../../models/puntuacion.model';
import { ServicioPuntuacionService } from '../../services/servicio-puntuacion.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";
import { TablaGenericaComponent, ConfiguracionTabla, ColumnaTabla } from '../../../../shared/components/tabla-generica/tabla-generica.component';
import { ResumenEstadisticasComponent, EstadisticaResumen } from '../../../../shared/components/resumen-estadisticas/resumen-estadisticas.component';

@Component({
  selector: 'app-historial-puntuacion-page',
  standalone: true,
  imports: [
    CommonModule,
    CargandoComponent,
    ErrorComponent,
    TituloPageComponent,
    VacioMensajeComponent,
    TablaGenericaComponent,
    ResumenEstadisticasComponent
  ],
  templateUrl: './historial-puntuacion-page.component.html',
  styleUrls: ['./historial-puntuacion-page.component.css']
})
export class HistorialPuntuacionPageComponent implements OnInit {
  private servicioPuntuacion = inject(ServicioPuntuacionService);

  registros: RegistroPuntuacion[] = [];
  estaCargando = signal(false);
  error = signal<string | null>(null);
  
  configuracionTabla: ConfiguracionTabla<RegistroPuntuacion> = {
    columnas: [],
    datos: [],
    claseFilas: 'puntuacion-row',
    mostrarHover: true
  };

  estadisticas: EstadisticaResumen[] = [];

  ngOnInit() {
    this.configurarTablaColumnas();
    this.cargarHistorialPuntuacion();
  }

  private configurarTablaColumnas() {
    this.configuracionTabla.columnas = [
      {
        campo: 'fecha',
        titulo: 'Fecha',
        tipo: 'fecha',
        icono: 'schedule'
      },
      {
        campo: 'origen',
        titulo: 'Origen',
        tipo: 'texto',
        icono: 'source'
      },
      {
        campo: 'estrategiaActiva',
        titulo: 'Estrategia',
        tipo: 'texto',
        icono: 'psychology'
      },
      {
        campo: 'puntos',
        titulo: 'Puntos',
        tipo: 'puntos',
        icono: 'stars',
        colorCondicional: (valor: string | number | boolean | Date) => {
          const numero = typeof valor === 'number' ? valor : Number(valor);
          return numero > 0 ? 'puntos-positivos' : 'puntos-negativos';
        }
      }
    ];
  }

  cargarHistorialPuntuacion() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.servicioPuntuacion.obtenerHistorialPuntuacion().subscribe({
      next: (response) => {
        this.registros = response.historial;
        this.configuracionTabla.datos = this.registros;
        this.calcularEstadisticas();
        this.estaCargando.set(false);
      },
      error: (err) => {
        console.error(err);
        this.error.set('Error al obtener historial de puntuación: ' + (err.error?.message || 'Error desconocido'));
        this.estaCargando.set(false);
      }
    });
  }

  private calcularEstadisticas() {
    const totalPuntos = this.calcularTotalPuntos();
    const puntosPositivos = this.registros.filter(r => r.puntos > 0).reduce((sum, r) => sum + r.puntos, 0);
    const puntosNegativos = this.registros.filter(r => r.puntos < 0).reduce((sum, r) => sum + Math.abs(r.puntos), 0);
    const totalRegistros = this.registros.length;

    this.estadisticas = [
      {
        label: 'Puntos Acumulados',
        valor: totalPuntos,
        colorEspecial: true
      },
      {
        label: 'Total de Actividades',
        valor: totalRegistros
      },
      {
        label: 'Puntos Ganados',
        valor: `+${puntosPositivos}`
      },
      {
        label: 'Puntos Perdidos',
        valor: `-${puntosNegativos}`
      }
    ];
  }

  calcularTotalPuntos(): number {
    return this.registros.reduce((total, registro) => total + registro.puntos, 0);
  }
}