import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface EstadisticaResumen {
  label: string;
  valor: string | number;
  colorEspecial?: boolean;
}

@Component({
  selector: 'app-resumen-estadisticas',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './resumen-estadisticas.component.html',
  styleUrls: ['./resumen-estadisticas.component.css']
})
export class ResumenEstadisticasComponent {
  @Input() estadisticas: EstadisticaResumen[] = [];
}