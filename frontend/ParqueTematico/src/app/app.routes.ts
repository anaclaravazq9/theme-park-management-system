import { Routes } from '@angular/router';
import { LoginPageComponent } from './features/auth/components/login-page/login-page.component';
import { InicioPageComponent } from './features/inicio/components/inicio-page/inicio-page.component';
import { guardaAuthGuard as GuardaAuth } from './core/guards/guarda-auth.guard';
import { AutoregistroPageComponent } from './features/registro/components/autoregistro-page/autoregistro-page.component';
import { ConfiguracionFechaHoraPageComponent } from './features/config-fecha/components/configuracion-fecha-hora-page/configuracion-fecha-hora-page.component';
import { TodosTicketsPageComponent } from './features/tickets/components/todos-tickets-page/todos-tickets-page.component';
import { TicketsVigentesPageComponent } from './features/tickets/components/tickets-vigentes-page/tickets-vigentes-page.component';
import { CompraTicketGeneralComponent } from './features/tickets/components/compra-ticket-general/compra-ticket-general.component';
import { CompraTicketEspecialComponent } from './features/tickets/components/compra-ticket-especial/compra-ticket-especial.component';
import { PerfilPageComponent } from './features/perfil/components/perfil-page/perfil-page.component';
import { NoEncontradoPageComponent } from './shared/components/no-encontrado-page/no-encontrado-page.component';
import { EventosPageComponent } from './features/eventos/components/eventos-page/eventos-page.component';
import { CrearEventoPageComponent } from './features/eventos/components/crear-evento-page/crear-evento-page.component';
import { CrearUsuarioPageComponent } from './features/registro/components/crear-usuario-page/crear-usuario-page.component';
import { ListarEstrategiasPageComponent } from './features/estrategias/components/listar-estrategias-page/listar-estrategias-page.component';
import { IngresoAtraccionPageComponent } from './features/visitas/components/ingreso-atraccion-page/ingreso-atraccion-page.component';
import { EgresoAtraccionPageComponent } from './features/visitas/components/egreso-atraccion-page/egreso-atraccion-page.component';
import { CrearAtraccionPageComponent } from './features/atracciones/components/crear-atraccion-page/crear-atraccion-page.component';
import { RecompensasPageComponent } from './features/recompensas/components/recompensas-page/recompensas-page.component';
import { CrearRecompensaPageComponent } from './features/recompensas/components/crear-recompensa-page/crear-recompensa-page.component';
import { CanjearRecompensaComponent } from './features/recompensas/components/canjear-recompensa/canjear-recompensa.component';
import { HistorialCanjesComponent } from './features/recompensas/components/historial-canjes/historial-canjes.component';
import { ListaAtraccionesComponent } from './features/atracciones/components/lista-atracciones/lista-atracciones.component';
import { DetalleAtraccionComponent } from './features/atracciones/components/detalle-atraccion/detalle-atraccion.component';
import { EditarAtraccionPageComponent } from './features/atracciones/components/editar-atraccion-page/editar-atraccion-page.component';
import { CrearIncidenciaPageComponent } from './features/atracciones/components/crear-incidencia-page/crear-incidencia-page.component';
import { CrearMantenimientoPreventivoPageComponent } from './features/atracciones/components/crear-mantenimiento-preventivo-page/crear-mantenimiento-preventivo-page.component';
import { ReporteUsoPageComponent } from './features/atracciones/components/reporte-uso-page/reporte-uso-page.component';
import { HistorialPuntuacionPageComponent } from './features/puntuacion/components/historial-puntuacion-page/historial-puntuacion-page.component';
import { RankingPageComponent } from './features/puntuacion/components/ranking-page/ranking-page.component';
import { ConsultarAforoComponent } from './features/atracciones/components/consultar-aforo/consultar-aforo.component';

export const routes: Routes = [
  { path: '', redirectTo: 'inicio', pathMatch: 'full'},
  { path: 'inicio', component: InicioPageComponent, canActivate: [GuardaAuth] },
  { path: 'login', component: LoginPageComponent },
  { path: 'registro', component: AutoregistroPageComponent},
  { path: 'configuracion-fecha-hora', component: ConfiguracionFechaHoraPageComponent },
  { path: 'tickets/vigentes',component: TicketsVigentesPageComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] }},
  { path: 'tickets/comprar-general', component: CompraTicketGeneralComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] }},
  { path: 'tickets/comprar-especial', component: CompraTicketEspecialComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] }},
  { path: 'tickets', component: TodosTicketsPageComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] }},
  { path: 'estrategias', component: ListarEstrategiasPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] } },
  { path: 'visitas/ingresar', component: IngresoAtraccionPageComponent, canActivate: [GuardaAuth], data: { roles: ['Operador'] } },
  { path: 'visitas/egresar', component: EgresoAtraccionPageComponent, canActivate: [GuardaAuth], data: { roles: ['Operador'] } },
  { path: 'perfil', component: PerfilPageComponent, canActivate: [GuardaAuth] },
  { path: 'eventos', component: EventosPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador', 'Visitante'] } },
  { path: 'eventos/crear', component: CrearEventoPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] } },
  { path: 'usuarios/crear', component: CrearUsuarioPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] } },
  { path: 'recompensas', component: RecompensasPageComponent, canActivate: [GuardaAuth] },
  { path: 'recompensas/crear', component: CrearRecompensaPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador', 'Operador'] } },
  { path: 'recompensas/canjear', component: CanjearRecompensaComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] } },
  { path: 'recompensas/historial', component: HistorialCanjesComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] } },
  { path: 'puntuacion/historial', component: HistorialPuntuacionPageComponent, canActivate: [GuardaAuth], data: { roles: ['Visitante'] } },
  { path: 'ranking', component: RankingPageComponent, canActivate: [GuardaAuth] },
  { path: 'atracciones', component: ListaAtraccionesComponent, canActivate: [GuardaAuth]},
  { path: 'atracciones/reporte-uso', component: ReporteUsoPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] }},
  { path: 'atracciones/consultar-aforo', component: ConsultarAforoComponent, canActivate: [GuardaAuth], data: { roles: ['Operador'] }},
  { path: 'atracciones/crear', component: CrearAtraccionPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] } },
  { path: 'atracciones/editar/:id', component: EditarAtraccionPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] }},
  { path: 'atracciones/:id/crear/incidencia', component: CrearIncidenciaPageComponent, canActivate: [GuardaAuth], data: { roles: ['Operador'] }},
  { path: 'atracciones/:id/crear/mantenimiento-preventivo', component: CrearMantenimientoPreventivoPageComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador'] }},
  { path: 'atracciones/:id', component: DetalleAtraccionComponent, canActivate: [GuardaAuth], data: { roles: ['Administrador', 'Operador'] }},
  { path: '404', component: NoEncontradoPageComponent },
  { path: '**', component: NoEncontradoPageComponent }
];
