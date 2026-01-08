import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { RankingDiarioItem } from '../../../../models/ranking-item.model';

@Component({
  selector: 'app-podio-posicion',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  templateUrl: './podio-posicion.component.html',
  styleUrls: ['./podio-posicion.component.css']
})
export class PodioPosicionComponent {
  @Input() usuario!: RankingDiarioItem;
  @Input() posicion: 1 | 2 | 3 = 1;

  get clasesPosicion(): string {
    const clases: { [key: number]: string } = {
      1: 'primero',
      2: 'segundo',
      3: 'tercero'
    };
    return clases[this.posicion];
  }

  get clasePedestal(): string {
    const clases: { [key: number]: string } = {
      1: 'primer-pedestal',
      2: 'segundo-pedestal',
      3: 'tercer-pedestal'
    };
    return clases[this.posicion];
  }
}
