import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { UsuarioRegistro } from '../../../models/usuario-registro.model';
import { Usuario } from '../../../models/usuario.model';

interface AutoregistrarUsuarioRequest {
  Nombre: string;
  Apellido: string;
  Email: string;
  Contrasena: string;
  FechaNacimiento: Date | string;
}

@Injectable({
  providedIn: 'root'
})
export class ServicioUsuariosService {
  private usuariosUrl = `${environment.apiUrl}/api/usuarios`;

  estaCargando = signal(false);
  error = signal<string | null>(null);
  registroExitoso = signal(false);
  
  constructor(private http: HttpClient) { }

  public autoregistrarUsuario(usuario: UsuarioRegistro) {
    this.estaCargando.set(true);
    this.error.set(null);
    
    this.http.post<Usuario>(this.usuariosUrl + '/registro', usuario).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.registroExitoso.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al registrar usuario: ' + (err.error.message || 'Error desconocido'));
      }
    });
  }

  public crearUsuario(usuario: UsuarioRegistro) {
    this.estaCargando.set(true);
    this.error.set(null);
    this.http.post<Usuario>(this.usuariosUrl, usuario).subscribe({
      next: () => {
        this.estaCargando.set(false);
        this.registroExitoso.set(true);
      },
      error: (err) => {
        this.estaCargando.set(false);
        console.error(err);
        this.error.set('Error al crear usuario: ' + (err.error.message || 'Error desconocido'));
      }
    });
  }
}