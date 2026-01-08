import { HttpInterceptorFn, HttpRequest, HttpHandlerFn } from '@angular/common/http';

export const tokenInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  const token = localStorage.getItem('token');

  // Incluir siempre el token en el header Authorization
  const authReq = token
    ? req.clone({ headers: req.headers.set('Authorization', token) })
    : req;
  
  return next(authReq);
};
