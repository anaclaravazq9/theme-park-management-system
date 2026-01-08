export interface EventoCreacion {
    nombre: string,
    fechaInicio: Date | null,
    aforo: number,
    costoAdicional: number,
    atraccionesIncluidas : number[]
}