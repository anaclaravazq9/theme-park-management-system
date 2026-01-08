import { Component } from '@angular/core';
import { EditarAtraccionFormComponent } from "../editar-atraccion-form/editar-atraccion-form.component";
import { MatCard } from "@angular/material/card";
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-editar-atraccion-page',
  imports: [EditarAtraccionFormComponent, MatCard, MatIcon],
  templateUrl: './editar-atraccion-page.component.html',
  styleUrl: './editar-atraccion-page.component.css'
})
export class EditarAtraccionPageComponent {

}
