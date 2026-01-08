import { HttpInterceptorFn, HttpRequest, HttpHandlerFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { ServicioAuthService } from '../services/servicio-auth.service';

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  const router = inject(Router);
  const authService = inject(ServicioAuthService);
  const snackBar = inject(MatSnackBar);
  
  return next(req).pipe(
    catchError((error) => {
      // Si hay un error de autenticación o autorización, en una request != login
      // notificar error y pedir login de nuevo
      const esLogin = req.url.includes('/api/sesiones') && req.method === 'POST';      
      if ((error.status === 401 || error.status === 403) && !esLogin) {
        authService.limpiarSesion();
        snackBar.open('Ha ocurrido un error con tu sesión. Por favor, inicia sesión nuevamente.', 'Cerrar', {
          duration: 5000,
          horizontalPosition: 'center',
          verticalPosition: 'top',
          panelClass: ['snackbar-error']
        });        
        router.navigate(['/login']);
      }
      return throwError(() => error);
    })
  );
};