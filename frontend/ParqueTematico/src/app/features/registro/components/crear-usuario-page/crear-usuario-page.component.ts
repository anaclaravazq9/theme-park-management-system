import { Component } from '@angular/core';
import { CrearUsuarioFormComponent } from "../crear-usuario-form/crear-usuario-form.component";
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-crear-usuario-page',
  imports: [CrearUsuarioFormComponent, MatCard, MatIcon],
  templateUrl: './crear-usuario-page.component.html',
  styleUrl: './crear-usuario-page.component.css'
})
export class CrearUsuarioPageComponent {

}
