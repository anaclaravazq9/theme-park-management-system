export interface UsuarioRegistro {
    nombre: string;
    apellido: string;
    email: string;
    contrasena: string;
    roles?: string[];
    fechaNacimiento: Date | null;
    membresia?: string;
}