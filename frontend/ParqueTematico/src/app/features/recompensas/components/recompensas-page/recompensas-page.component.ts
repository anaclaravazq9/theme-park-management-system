import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { ListaRecompensasComponent } from '../lista-recompensas/lista-recompensas.component';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-recompensas-page',
  imports: [CommonModule, MatIconModule, ListaRecompensasComponent, TituloPageComponent],
  templateUrl: './recompensas-page.component.html',
  styleUrl: './recompensas-page.component.css'
})
export class RecompensasPageComponent {

}
