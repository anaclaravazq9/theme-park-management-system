import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Sesion } from '../../models/sesion.model';
import { Usuario } from '../../models/usuario.model';

@Injectable({
  providedIn: 'root'
})
export class ServicioAuthService {
  private sesionesUrl = `${environment.apiUrl}/api/sesiones`;
  private usuariosUrl = `${environment.apiUrl}/api/usuarios`;

  hayUsuarioLogueado = signal(localStorage.getItem('token') !== null);
  estaCargando = signal(false);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) { }

  public login(email: string, contrasena: string) {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.post<Sesion>(this.sesionesUrl, { email, contrasena }).subscribe({
        next: (response) => {
        localStorage.setItem('token', response.token);
        
        // Obtener usuario para guardar rol
        const token = response.token;
        this.cargarRoles(token);
      },
      error: (err) => {
        console.error(err);
        this.error.set(err.error.message ? 'Error al iniciar sesión: ' + err.error.message : 'Error al iniciar sesión');
        this.estaCargando.set(false);
      },
    });
  }

  public logout() {
    this.estaCargando.set(true);
    this.error.set(null);

    this.http.put(this.sesionesUrl, {}).subscribe({
        next: () => {
          this.limpiarSesion();
          this.estaCargando.set(false);
        },
        error: (err) => {
          console.error(err);
          this.error.set(err.error.message ? 'Error al cerrar sesión: ' + err.error.message : 'Error al cerrar sesión');
          this.estaCargando.set(false);
        }
      });
  }

  public limpiarSesion() {
    localStorage.removeItem('token');
    localStorage.removeItem('roles');
    this.hayUsuarioLogueado.set(false);
  }

  public rolesUsuarioLogueado(): string[] {
    this.cargarRoles(localStorage.getItem('token') || '');
    const roles = localStorage.getItem('roles');
    return roles ? JSON.parse(roles) : [];
  }

  private cargarRoles(token: string) {
     this.http.get<Usuario>(this.usuariosUrl, { headers: { Authorization: token } }).subscribe({
          next: (usuario) => {
            localStorage.setItem('roles', JSON.stringify(usuario.roles));
            this.hayUsuarioLogueado.set(true);
            this.estaCargando.set(false);
          },
          error: (err) => {
            console.error(err);
            this.error.set('Error al obtener datos del usuario: ' + (err.error.message || 'Error desconocido'));
            this.estaCargando.set(false);
          }
        });
  }
}