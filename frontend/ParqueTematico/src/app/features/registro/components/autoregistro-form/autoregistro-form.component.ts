import { Component, effect, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { FormRegistroBaseComponent } from '..//form-registro-base/form-registro-base.component';
import { ServicioUsuariosService } from '../../services/servicio-usuarios.service';
import { UsuarioRegistro } from '../../../../models/usuario-registro.model';
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { MatIcon } from "@angular/material/icon";
import { MatCard } from "@angular/material/card";
import { Router, RouterModule } from '@angular/router';
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";

@Component({
  selector: 'app-autoregistro-form',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    FormRegistroBaseComponent,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule,
    CargandoComponent,
    ErrorComponent,
    MatIcon,
    MatCard,
    RouterModule,
    BotonComponent,
    FormDateComponent
  ],
  templateUrl: './autoregistro-form.component.html',
  styleUrls: ['./autoregistro-form.component.css']
})
export class AutoregistroFormComponent implements OnInit {
  private servicioUsuarios = inject(ServicioUsuariosService);
  private router = inject(Router);

  usuario: UsuarioRegistro = { nombre: '', apellido: '', email: '', contrasena: '', fechaNacimiento: null };

  registroExitoso = this.servicioUsuarios.registroExitoso;
  estaCargando = this.servicioUsuarios.estaCargando;
  error = this.servicioUsuarios.error;

  ngOnInit() {
    if (this.error()) {
      this.error.set('');
    }
  }

  constructor() {
    effect(() => {
      if (this.servicioUsuarios.registroExitoso()) {
        this.resetForm();
      }
    });
  }

  submit() {
    if (!this.usuario.fechaNacimiento) {
      this.error.set('Error al registrar usuario: Fecha de nacimiento inválida.');
      return;
    }
    this.servicioUsuarios.autoregistrarUsuario(this.usuario);
  }

  resetForm() {
    this.usuario = { nombre: '', apellido: '', email: '', contrasena: '', fechaNacimiento: null };
  }

  redirigirLogin() {
    this.router.navigate(['/login']);
  }
}
