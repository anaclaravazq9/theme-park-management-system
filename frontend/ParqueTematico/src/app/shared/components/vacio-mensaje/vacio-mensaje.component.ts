import { Component, Input } from '@angular/core';
import { MatIconModule } from "@angular/material/icon";
import { MatCard } from "@angular/material/card";

@Component({
  selector: 'app-vacio-mensaje',
  standalone: true,
  imports: [MatIconModule, MatCard],
  templateUrl: './vacio-mensaje.component.html',
  styleUrl: './vacio-mensaje.component.css'
})
export class VacioMensajeComponent {
  @Input() mensaje: string = 'No hay elementos para mostrar.';
  @Input() icono: string = 'sentiment_dissatisfied';
  @Input() subtitulo: string = '';
}
