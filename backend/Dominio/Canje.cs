namespace Dominio;

public class Canje
{
    public int Id { get; set; }
    public DateTime FechaCanje { get; set; }
    public Usuario Visitante { get; set; }
    public Recompensa Recompensa { get; set; }

    public Canje()
    {
        // Constructor para EFCore
        Visitante = null!;
        Recompensa = null!;
    }

    public Canje(DateTime fechaCanje, Usuario visitante, Recompensa recompensa)
    {
        FechaCanje = fechaCanje;
        Visitante = visitante;
        Recompensa = recompensa;
    }
}
