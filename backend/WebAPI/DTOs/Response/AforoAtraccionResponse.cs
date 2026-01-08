namespace WebAPI.DTOs.Response;

public class AforoAtraccionResponse(int ocupados, int libres)
{
    public int Ocupados { get; } = ocupados;
    public int Libres { get; } = libres;
}
