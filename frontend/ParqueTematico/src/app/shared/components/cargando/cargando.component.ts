import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-cargando',
  standalone: true,
  imports: [CommonModule, MatProgressSpinnerModule],
  templateUrl: './cargando.component.html',
  styleUrls: ['./cargando.component.css']
})
export class CargandoComponent {
  @Input() mensaje: string = 'Cargando...';
  @Input() diametro: number = 40;
}