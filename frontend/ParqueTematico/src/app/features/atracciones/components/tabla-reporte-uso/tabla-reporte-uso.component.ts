import { Component, Input, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatSortModule, Sort } from '@angular/material/sort';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ItemReporteUso } from '../../../../models/item-reporte-uso.model';
import { VacioMensajeComponent } from '../../../../shared/components/vacio-mensaje/vacio-mensaje.component';

@Component({
  selector: 'app-tabla-reporte-uso',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatSortModule,
    MatCardModule,
    MatIconModule,
    VacioMensajeComponent
  ],
  templateUrl: './tabla-reporte-uso.component.html',
  styleUrl: './tabla-reporte-uso.component.css'
})
export class TablaReporteUsoComponent implements OnChanges {
  @Input() reporte: ItemReporteUso[] = [];
  
  columnas: string[] = ['nombreAtraccion', 'cantidadVisitas'];
  reporteOrdenado: ItemReporteUso[] = [];

  ngOnChanges(): void {
    this.reporteOrdenado = [...this.reporte];
  }

  // funciones para ordenar la tabla, con [dataSource] de MatTable
  ordenarReporte(sort: Sort): void {
    const data = [...this.reporte];
    
    if (!sort.active || sort.direction === '') {
      this.reporteOrdenado = data;
      return;
    }

    this.reporteOrdenado = data.sort((a, b) => {
      const isAsc = sort.direction === 'asc';
      switch (sort.active) {
        case 'nombreAtraccion':
          return this.compare(a.nombreAtraccion, b.nombreAtraccion, isAsc);
        case 'cantidadVisitas':
          return this.compare(a.cantidadVisitas, b.cantidadVisitas, isAsc);
        default:
          return 0;
      }
    });
  }

  private compare(a: number | string, b: number | string, isAsc: boolean): number {
    return (a < b ? -1 : 1) * (isAsc ? 1 : -1);
  }
}
