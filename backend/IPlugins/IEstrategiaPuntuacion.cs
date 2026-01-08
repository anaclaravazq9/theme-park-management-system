namespace IPlugins;

public interface IEstrategiaPuntuacion
{
    string Tipo { get; }
    int CalcularPuntos(string jsonVisitaCalculo, string jsonVisitasPrevias);
}
