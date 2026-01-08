import { Injectable } from "@angular/core";

@Injectable({
  providedIn: 'root'
})
export class ServicioRolesService {
    public administradorLogueado(): boolean {
        return localStorage.getItem('roles')?.includes('Administrador') || false;
    }

    public operadorLogueado(): boolean {
        return localStorage.getItem('roles')?.includes('Operador') || false;
    }

    public visitanteLogueado(): boolean {
        return localStorage.getItem('roles')?.includes('Visitante') || false;
    }
}