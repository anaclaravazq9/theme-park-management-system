import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";
import { MatFormField, MatFormFieldModule, MatLabel } from "@angular/material/form-field";
import { MatOption } from "@angular/material/core";
import { MatSelect, MatSelectModule } from "@angular/material/select";
import { FormNumberComponent } from "../../../../shared/components/form-number/form-number.component";
import { FormDescripcionTextComponent } from "../../../../shared/components/form-descripcion-text/form-descripcion-text.component";
import { AtraccionCreacion } from '../../../../models/atraccion-creacion.model';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-form-atraccion',
  imports: [FormTextComponent, MatFormField, MatLabel, MatOption, MatSelect, FormNumberComponent, FormDescripcionTextComponent, FormNumberComponent, FormTextComponent, MatFormFieldModule, MatSelectModule, MatInputModule, FormsModule, FormDescripcionTextComponent],
  templateUrl: './form-atraccion.component.html',
  styleUrl: './form-atraccion.component.css'
})
export class FormAtraccionComponent {
  @Input() atraccion!: AtraccionCreacion;
  @Output() atraccionChange = new EventEmitter<AtraccionCreacion>();
}
