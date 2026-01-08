import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ListaEventosComponent } from '../lista-eventos/lista-eventos.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-eventos-page',
  standalone: true,
  imports: [CommonModule, ListaEventosComponent, TituloPageComponent],
  templateUrl: './eventos-page.component.html',
  styleUrls: ['./eventos-page.component.css']
})
export class EventosPageComponent { }
