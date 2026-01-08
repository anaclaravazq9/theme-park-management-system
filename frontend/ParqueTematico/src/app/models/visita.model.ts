export interface VisitaRequest {
  atraccionId: number;
  codigoAcceso: string; // QR del ticket o GUID de la pulsera
  esTicket: boolean; // true para ticket, false para pulsera
}

export interface VisitaResponse {
  mensaje: string;
  exito: boolean;
}