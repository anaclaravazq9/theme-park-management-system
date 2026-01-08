import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-porcentaje-ocupacion',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './porcentaje-ocupacion.component.html',
  styleUrls: ['./porcentaje-ocupacion.component.css']
})
export class PorcentajeOcupacionComponent {
  @Input() porcentaje: number = 0;
}
