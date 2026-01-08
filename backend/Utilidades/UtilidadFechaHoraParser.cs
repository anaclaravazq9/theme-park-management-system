using System.Globalization;
using Excepciones;

namespace Utilidades;

public static class UtilidadFechaHoraParser
{
    private const string _formato = "yyyy-MM-ddTHH:mm";

    public static DateTime ConvertirStringAFecha(string valor)
    {
        if(string.IsNullOrWhiteSpace(valor))
        {
            throw new ExcepcionDeArgumento("La fecha/hora no puede ser vacía.");
        }

        if(!DateTime.TryParseExact(
               valor,
               _formato,
               CultureInfo.InvariantCulture,
               DateTimeStyles.None,
               out DateTime resultado))
        {
            throw new ExcepcionDeArgumento($"El valor '{valor}' no tiene el formato esperado '{_formato}'.");
        }

        return resultado;
    }

    public static string ConvertirFechaAString(DateTime fecha)
    {
        return fecha.ToString(_formato);
    }
}
