namespace WebAPI.DTOs.Response;

public class RankingDiarioResponse(List<(string Email, string Nombre, string Apellido, int Puntos)> ranking)
{
    public List<RankingDiarioItem> Ranking { get; } = ranking
            .Select(r => new RankingDiarioItem(r.Email, r.Nombre, r.Apellido, r.Puntos))
            .ToList();
}
