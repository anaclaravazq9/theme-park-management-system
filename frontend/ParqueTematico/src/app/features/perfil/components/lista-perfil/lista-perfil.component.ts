import { Component, effect, inject } from '@angular/core';
import { ServicioPerfilUsuariosService } from '../../services/servicio-perfil-usuarios.service';
import { UsuarioRegistro } from '../../../../models/usuario-registro.model';
import { ItemEditableComponent } from "../../../../shared/components/item-editable/item-editable.component";
import { FechaEditableComponent } from '../../../../shared/components/fecha-editable/fecha-editable.component';
import { ExitoComponent } from "../../../../shared/components/exito/exito.component";
import { ErrorComponent } from "../../../../shared/components/error/error.component";
import { CargandoComponent } from "../../../../shared/components/cargando/cargando.component";
import { Usuario } from '../../../../models/usuario.model';
import { FormatearMembresiaPipe } from '../../../../shared/pipes/formatear-membresia.pipe';

@Component({
  selector: 'app-lista-perfil',
  imports: [ItemEditableComponent, ExitoComponent, ErrorComponent, CargandoComponent, FechaEditableComponent, FormatearMembresiaPipe],
  templateUrl: './lista-perfil.component.html',
  styleUrl: './lista-perfil.component.css'
})
export class ListaPerfilComponent {
  private servicioPerfilUsuarios = inject(ServicioPerfilUsuariosService);

  usuarioLogueado = this.servicioPerfilUsuarios.usuarioLogueado;
  estaCargando = this.servicioPerfilUsuarios.estaCargando;
  error = this.servicioPerfilUsuarios.error;
  edicionExitosa = this.servicioPerfilUsuarios.edicionExitosa;

  constructor() {
    effect(() => {
      if (this.servicioPerfilUsuarios.edicionExitosa()) {
        this.servicioPerfilUsuarios.cargarUsuarioLogueado();
        // limpiar el mensaje de éxito luego de unos segundos
        setTimeout(() => {
          this.servicioPerfilUsuarios.edicionExitosa.set(false);
        }, 3000);
      }
    });
  }

  ngOnInit() {
    this.servicioPerfilUsuarios.cargarUsuarioLogueado();
  }

  esVisitante(): boolean {
    const usuario = this.usuarioLogueado();
    return usuario != null && usuario.roles.includes('Visitante');
  }

  actualizarCampo(campo: keyof UsuarioRegistro, nuevoValor: string) {
    const usuarioActual = this.usuarioLogueado();
    if (!usuarioActual) return;

    this.editarUsuario(campo, nuevoValor, usuarioActual);
  }

  actualizarFecha(nuevoValor: Date | null) {
    const usuarioActual = this.usuarioLogueado();
    if (!usuarioActual) return;

    if (!nuevoValor) {
      this.error.set('Error al editar usuario: Fecha de nacimiento inválida.');
      return;
    }

    const usuarioEditado: UsuarioRegistro = {
      ...usuarioActual,
      contrasena: '',
      fechaNacimiento: nuevoValor
    };
    this.servicioPerfilUsuarios.editarUsuario(usuarioEditado);
  }

  private editarUsuario(campo: keyof UsuarioRegistro, nuevoValor: string, usuarioActual: Usuario) {
    if (campo === 'contrasena') {
      if(nuevoValor.trim() === '') {
        this.error.set('La nueva contraseña no puede estar vacía.');
        return;
      }
      else {
        const usuarioEditado: UsuarioRegistro = {
          nombre: usuarioActual.nombre,
          apellido: usuarioActual.apellido,
          email: usuarioActual.email,
          contrasena: nuevoValor,
          fechaNacimiento: usuarioActual.fechaNacimiento
        };
        this.servicioPerfilUsuarios.editarUsuario(usuarioEditado);
      }
    }
    else {
      const usuarioEditado: UsuarioRegistro = {
        ...usuarioActual,
        contrasena: '',
        [campo]: nuevoValor
      };
      this.servicioPerfilUsuarios.editarUsuario(usuarioEditado);
    }
  }
}