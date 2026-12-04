namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Catálogo estático que identifica as bases de cálculo que exigem apontamento ou apuração de referência quantitativa
/// (Horas, Dias ou Unidades), diferenciando-as das rubricas puramente monetárias (Value).
/// </summary>
public static class EventCalculationBaseReferenceCatalog
{
    private static readonly HashSet<ECalculationBase> _referenceCalculationBases =
    [
        ECalculationBase.Hour,
        ECalculationBase.Day,
        ECalculationBase.Unit
    ];

    /// <summary>
    /// Retorna todas as bases de cálculo configuradas para operar com referência quantitativa.
    /// </summary>
    public static IReadOnlyCollection<ECalculationBase> ReferenceBases => _referenceCalculationBases;

    /// <summary>
    /// Valida em tempo constante O(1) se a base de cálculo informada exige apuração de referência.
    /// </summary>
    /// <param name="calculationBase">Tipo da base de cálculo da rubrica.</param>
    /// <returns><c>true</c> se a base utilizar referência (Hora, Dia, Unidade); caso contrário, <c>false</c>.</returns>
    public static bool IsReferenceCalculationBase(ECalculationBase calculationBase)
    {
        return _referenceCalculationBases.Contains(calculationBase);
    }
}
