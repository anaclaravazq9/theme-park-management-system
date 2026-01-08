import { Component, inject, OnInit, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ServicioCanjesService } from '../../services/servicio-canjes.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";
import { VacioMensajeComponent } from "../../../../shared/components/vacio-mensaje/vacio-mensaje.component";
import { TablaGenericaComponent, ConfiguracionTabla } from '../../../../shared/components/tabla-generica/tabla-generica.component';
import { ResumenEstadisticasComponent, EstadisticaResumen } from '../../../../shared/components/resumen-estadisticas/resumen-estadisticas.component';
import { Canje } from '../../../../models/canje.model';

@Component({
  selector: 'app-historial-canjes',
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
  templateUrl: './historial-canjes.component.html',
  styleUrls: ['./historial-canjes.component.css']
})
export class HistorialCanjesComponent implements OnInit {
  private servicioCanjes = inject(ServicioCanjesService);

  estaCargando = this.servicioCanjes.estaCargando;
  error = this.servicioCanjes.error;
  canjes = this.servicioCanjes.canjes;

  configuracionTabla: ConfiguracionTabla<Canje> = {
    columnas: [],
    datos: [],
    claseFilas: 'canje-row',
    mostrarHover: true
  };

  estadisticas: EstadisticaResumen[] = [];

  constructor() {
    effect(() => {
      const canjesData = this.canjes();
      this.configuracionTabla.datos = canjesData;
      this.calcularEstadisticas();
    });
  }

  ngOnInit() {
    this.configurarTablaColumnas();
    this.servicioCanjes.cargarCanjes();
  }

  private configurarTablaColumnas() {
    this.configuracionTabla.columnas = [
      {
        campo: 'fechaCanje',
        titulo: 'Fecha',
        tipo: 'fecha',
        icono: 'schedule'
      },
      {
        campo: 'recompensaNombre',
        titulo: 'Recompensa',
        tipo: 'texto',
        icono: 'card_giftcard'
      },
      {
        campo: 'costoPuntos',
        titulo: 'Puntos',
        tipo: 'numero',
        icono: 'stars'
      }
    ];
  }

  private calcularEstadisticas() {
    const totalCanjes = this.canjes().length;
    const totalPuntosGastados = this.canjes().reduce((sum, canje) => sum + canje.costoPuntos, 0);

    this.estadisticas = [
      {
        label: 'Total de canjes',
        valor: totalCanjes,
        colorEspecial: true
      },
      {
        label: 'Puntos gastados',
        valor: totalPuntosGastados
      }
    ];
  }
}
