import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { tokenInterceptor } from './core/interceptors/token.interceptor';
import { authInterceptor } from './core/interceptors/auth-interceptor';
// Importar los proveedores necesarios para la localización y formatos de fecha DD/MM/YYYY
import { provideNativeDateAdapter } from '@angular/material/core';
import { MAT_DATE_FORMATS } from '@angular/material/core';
import { LOCALE_ID } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localeEsUy from '@angular/common/locales/es-UY';

// Registrar los datos de localización para 'es-UY'
registerLocaleData(localeEsUy);
// Definir los formatos de fecha
export const MY_DATE_FORMATS = {
  parse: {
    dateInput: 'DD/MM/YYYY',
  },
  display: {
    dateInput: 'dd/MM/yyyy',
    monthYearLabel: 'MMMM yyyy',
    dateA11yLabel: 'dd/MM/yyyy',
    monthYearA11yLabel: 'MMMM yyyy',
  },
};

export const appConfig: ApplicationConfig = {
  providers: [provideZoneChangeDetection({ eventCoalescing: true }), provideRouter(routes), // registro de Http Client para integración con API
  provideHttpClient(withInterceptors([tokenInterceptor, authInterceptor])), // registro de interceptors: token y autenticación/autorización
  provideNativeDateAdapter(),
  { provide: LOCALE_ID, useValue: 'es-UY' },
  { provide: MAT_DATE_FORMATS, useValue: MY_DATE_FORMATS }
  ]
};