namespace Payroll.Engine.Domain.Extensions;

/// <summary>
/// Métodos de extensão para conversão bidirecional entre horas sexagesimais (relógio: HH.MM)
/// e horas decimais/centesimais (cálculo: HH.CC).
/// </summary>
public static class DecimalExtensions
{
    /// <summary>
    /// Converte uma quantidade de horas em formato decimal (Ex: 10.25) para o formato relógio/sexagesimal (Ex: 10.15).
    /// </summary>    
    public static decimal DecimalToHour(this decimal value)
    {
        if (value == 0m) 
        {
            return 0m;
        }

        decimal integerHours = Math.Truncate(value);
        decimal minutes = Math.Round(((value - integerHours) * 100m) * 0.6m, 0, MidpointRounding.AwayFromZero);

        // Ajuste de virada de hora caso o arredondamento atinja 60 minutos (ex: 10.995 -> 11.00)
        if (Math.Abs(minutes) >= 60m)
        {
            integerHours += value > 0m ? 1m : -1m;
            minutes = 0m;
        }

        return integerHours + (minutes / 100m);
    }
    
    /// <summary>
    /// Converte uma quantidade de horas em formato relógio/sexagesimal (Ex: 10.15 = 10h15min) 
    /// para o formato decimal (Ex: 10.25) utilizado em multiplicações financeiras.
    /// </summary>
    /// <param name="value">Valor em horas sexagesimais (HH.MM).</param>
    /// <param name="decimalPlaces">Precisão decimal da fração de hora (padrão: 4 casas para evitar perda em dízimas como 10min = 0.1667).</param>
    public static decimal HourToDecimal(this decimal value, int decimalPlaces = 4)
    {
        if (value == 0m) 
        {
            return 0m;
        }

        decimal integerHours = Math.Truncate(value);
        decimal minutes = (value - integerHours) * 100m;

        if (Math.Abs(minutes) >= 60m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                "Invalid sexagesimal hour format: minutes cannot be equal to or greater than 60.");
        }

        decimal decimalFraction = (minutes / 60m);
        return Math.Round(integerHours + decimalFraction, decimalPlaces, MidpointRounding.AwayFromZero);
    }    
}