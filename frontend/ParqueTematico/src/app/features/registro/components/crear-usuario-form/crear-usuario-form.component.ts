import { Component, effect, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ServicioUsuariosService } from '../../services/servicio-usuarios.service';
import { FormRegistroBaseComponent } from "../form-registro-base/form-registro-base.component";
import { BotonComponent } from "../../../../shared/components/boton/boton.component";
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { FormDateComponent } from "../../../../shared/components/form-date/form-date.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { UsuarioRegistro } from '../../../../models/usuario-registro.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatCheckbox } from '@angular/material/checkbox';
import { MembresiaSelectComponent } from "../../../../shared/components/membresia-select/membresia-select.component";

@Component({
  selector: 'app-crear-usuario-form',
  standalone: true,
  imports: [FormRegistroBaseComponent, BotonComponent, ExitoComponent, ErrorComponent, FormDateComponent, CargandoComponent, FormsModule, CommonModule, MatCheckbox, MembresiaSelectComponent],
  templateUrl: './crear-usuario-form.component.html',
  styleUrl: './crear-usuario-form.component.css'
})
export class CrearUsuarioFormComponent {
  private servicioUsuarios = inject(ServicioUsuariosService);
  private router = inject(Router);

  usuario: UsuarioRegistro = { nombre: '', apellido: '', email: '', contrasena: '', fechaNacimiento: null, roles: [], membresia: undefined };
  rolesDisponibles: string[] = ['Administrador', 'Operador', 'Visitante'];

  registroExitoso = this.servicioUsuarios.registroExitoso;
  estaCargando = this.servicioUsuarios.estaCargando;
  error = this.servicioUsuarios.error;

  constructor() {
    effect(() => {
      if (this.servicioUsuarios.registroExitoso()) {
        this.resetForm();
      }
    });
  }

  submit() {
    if (this.usuario.roles!.includes('Visitante') && !this.usuario.fechaNacimiento) {
      this.error.set('Error al crear usuario: Fecha de nacimiento inválida.');
      return;
    }
    this.servicioUsuarios.crearUsuario(this.usuario);
    // mostrar mensaje de éxito solo por 4 segundos
    setTimeout(() => {
        this.servicioUsuarios.registroExitoso.set(false);
      }, 4000);
  }

  resetForm() {
    this.usuario = { nombre: '', apellido: '', email: '', contrasena: '', fechaNacimiento: null, roles: [], membresia: undefined };
  }

  redirigirInicio() {
    this.router.navigate(['/inicio']);
  }

  toggleRol(rol: string) {
    const index = this.usuario.roles!.indexOf(rol);
    if (index === -1) {
      this.usuario.roles!.push(rol);
    } else {
      this.usuario.roles!.splice(index, 1);
    }
  }
}
