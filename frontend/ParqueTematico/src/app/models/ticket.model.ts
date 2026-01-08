export interface ObtenerTicketResponse {
  id: number;
  qr: string;
  fecha: string;
  eventoId?: number | null;
}

export interface ObtenerTicketsResponse {
  tickets: ObtenerTicketResponse[];
}

export type TipoTicket = 'General' | 'Especial';

export interface CrearTicketRequest {
  tipoTicket: TipoTicket;
  fecha: Date | null;
  eventoId?: number | null;
}

export interface CrearTicketResponse {
  id: number;
  qr: string;
  fecha: Date | null;
  eventoId?: number | null;
}
