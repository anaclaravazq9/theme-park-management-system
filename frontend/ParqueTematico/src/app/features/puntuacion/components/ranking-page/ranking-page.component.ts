import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { ServicioPuntuacionService } from '../../services/servicio-puntuacion.service';
import { CargandoComponent } from '../../../../shared/components/cargando/cargando.component';
import { ErrorComponent } from '../../../../shared/components/error/error.component';
import { VacioMensajeComponent } from '../../../../shared/components/vacio-mensaje/vacio-mensaje.component';
import { TituloPageComponent } from '../../../../shared/components/titulo-page/titulo-page.component';
import { TablaGenericaComponent, ColumnaTabla, ConfiguracionTabla } from '../../../../shared/components/tabla-generica/tabla-generica.component';
import { PodioPosicionComponent } from '../podio-posicion/podio-posicion.component';
import { RankingDiarioItem } from '../../../../models/ranking-item.model';

@Component({
  selector: 'app-ranking-page',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    CargandoComponent,
    ErrorComponent,
    VacioMensajeComponent,
    TituloPageComponent,
    TablaGenericaComponent,
    PodioPosicionComponent
  ],
  templateUrl: './ranking-page.component.html',
  styleUrls: ['./ranking-page.component.css']
})
export class RankingPageComponent implements OnInit {
  private servicioPuntuacion = inject(ServicioPuntuacionService);

  estaCargando = this.servicioPuntuacion.estaCargandoRanking;
  error = this.servicioPuntuacion.errorRanking;
  ranking = this.servicioPuntuacion.ranking;

  columnasTabla: ColumnaTabla<RankingDiarioItem>[] = [
    { campo: 'posicion', titulo: 'Posición', tipo: 'numero' },
    { campo: 'nombre', titulo: 'Nombre', tipo: 'texto' },
    { campo: 'apellido', titulo: 'Apellido', tipo: 'texto' },
    { campo: 'email', titulo: 'Email', tipo: 'texto' },
    { campo: 'puntos', titulo: 'Puntos', tipo: 'numero', icono: 'star' }
  ];

  ngOnInit() {
    console.log('RankingPageComponent inicializado');
    this.servicioPuntuacion.obtenerRankingDiario();
  }

  get top3(): RankingDiarioItem[] {
    return this.ranking()?.ranking.slice(0, 3) || [];
  }

  get restoRanking(): RankingDiarioItem[] {
    const rankingCompleto = this.ranking()?.ranking || [];
    return rankingCompleto.slice(3).map((item, index) => ({
      posicion: index + 4,
      nombre: item.nombre,
      apellido: item.apellido,
      email: item.email,
      puntos: item.puntos
    }));
  }

  get todosParaTabla(): RankingDiarioItem[] {
    const rankingCompleto = this.ranking()?.ranking || [];
    return rankingCompleto.map((item, index) => ({
      posicion: index + 1,
      nombre: item.nombre,
      apellido: item.apellido,
      email: item.email,
      puntos: item.puntos
    }));
  }

  get configuracionTabla(): ConfiguracionTabla<RankingDiarioItem> {
    return {
      columnas: this.columnasTabla,
      datos: this.restoRanking,
      mostrarHover: true
    };
  }
}
