export interface EstrategiaResponse {
  estrategia: string;
}

export interface ObtenerEstrategiasResponse {
  estrategias: string[];
}

export interface CambiarEstrategiaRequest {
  nombreEstrategia: string;
}
