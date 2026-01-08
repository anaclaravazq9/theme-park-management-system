namespace WebAPI.DTOs.Response;

public class RankingDiarioItem(string email, string nombre, string apellido, int puntos)
{
    public string Email { get; } = email;
    public string Nombre { get; } = nombre;
    public string Apellido { get; } = apellido;
    public int Puntos { get; } = puntos;
}
