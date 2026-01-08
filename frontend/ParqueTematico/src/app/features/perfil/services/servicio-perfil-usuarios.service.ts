import { Injectable, signal } from '@angular/core';
import { Usuario } from '../../../models/usuario.model';
import { UsuarioRegistro } from '../../../models/usuario-registro.model';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ServicioPerfilUsuariosService {
  private usuariosUrl = `${environment.apiUrl}/api/usuarios`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  edicionExitosa = signal(false);
  usuarioLogueado = signal<Usuario | null>(null);
  
  constructor(private http: HttpClient) { }

  public editarUsuario(usuario: UsuarioRegistro) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.put<Usuario>(this.usuariosUrl, usuario).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.edicionExitosa.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al editar usuario: ' + err.error.message : 'Error al editar usuario');
      }
    });
  }

   public cargarUsuarioLogueado() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.get<Usuario>(this.usuariosUrl).subscribe({
      next: (usuario) => {
        this.usuarioLogueado.set(usuario);
        this.estaCargando.set(false);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set(err.error.message ? 'Error al cargar usuario: ' + err.error.message : 'Error al cargar usuario');
      }
    });
  }
}
