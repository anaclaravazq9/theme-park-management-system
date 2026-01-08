import { Component, Output, EventEmitter, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { UsuarioRegistro } from '../../../../models/usuario-registro.model';
import { MatIconModule } from '@angular/material/icon';
import { FormTextComponent } from "../../../../shared/components/form-text/form-text.component";

@Component({
  selector: 'app-form-registro-base',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, FormTextComponent],
  templateUrl: './form-registro-base.component.html',
  styleUrls: ['./form-registro-base.component.css']
})
export class FormRegistroBaseComponent {

  @Input() usuario!: UsuarioRegistro;
  @Output() usuarioChange = new EventEmitter<UsuarioRegistro>();

  mostrarContrasena = false;

  toggleMostrarContrasena() {
    this.mostrarContrasena = !this.mostrarContrasena;
  }
}