import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { ServicioAuthService } from '../services/servicio-auth.service';

export const guardaAuthGuard: CanActivateFn = (route, state) => {
  const servicioAuth = inject(ServicioAuthService);
  const router = inject(Router);
  if (!servicioAuth.hayUsuarioLogueado()) {
    router.navigate(['/login']);
    return false;
  }
  else {
    const rolesRequeridos = (route.data['roles'] as string[]) || [];
    if (rolesRequeridos.length > 0) {
      const rolesUsuario = servicioAuth.rolesUsuarioLogueado();
      const tieneRol = rolesRequeridos.some(r => rolesUsuario.includes(r));

      if (!tieneRol) {
        router.navigate(['/inicio']);
        return false;
      }
    }
    return true;
  };
}
