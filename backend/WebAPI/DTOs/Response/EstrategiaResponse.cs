using IPlugins;

namespace WebAPI.DTOs.Response;

public class EstrategiaResponse(IEstrategiaPuntuacion estrategia)
{
    public string Estrategia { get; } = estrategia.Tipo;
}
