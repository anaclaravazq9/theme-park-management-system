namespace Utilidades;

public static class UtilidadEncriptacion
{
    public static string Encriptar(string contrasena)
    {
        return BCrypt.Net.BCrypt.HashPassword(contrasena);
    }

    public static bool Autenticar(string contrasenaIngresada, string contrasenaEncriptada)
    {
        return BCrypt.Net.BCrypt.Verify(contrasenaIngresada, contrasenaEncriptada);
    }
}
