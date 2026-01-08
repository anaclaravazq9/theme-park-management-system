import { Component, Input, input } from '@angular/core';
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-titulo-page',
  imports: [MatIcon],
  templateUrl: './titulo-page.component.html',
  styleUrl: './titulo-page.component.css'
})
export class TituloPageComponent {
@Input() titulo: string = '';
@Input() subtitulo: string = '';  
@Input() icono: string = '';
@Input() sinIcono: boolean = false;
}
