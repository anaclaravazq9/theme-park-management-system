import { Component } from '@angular/core';
import { ListaPerfilComponent } from '../../components/lista-perfil/lista-perfil.component';
import { BotonLogoutComponent } from '../boton-logout/boton-logout.component';
import { CommonModule } from '@angular/common';
import { TituloPageComponent } from "../../../../shared/components/titulo-page/titulo-page.component";

@Component({
  selector: 'app-perfil-page',
  standalone: true,
  imports: [CommonModule, ListaPerfilComponent, BotonLogoutComponent, TituloPageComponent],
  templateUrl: './perfil-page.component.html',
  styleUrls: ['./perfil-page.component.css']
})
export class PerfilPageComponent {}
