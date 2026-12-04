namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Catálogo estático de domínio que centraliza os códigos de natureza tributária e encargos legais
/// (como INSS, IRRF e retenções estatutárias) sujeitos a regras fiscais específicas de arredondamento/truncamento.
/// NOTA DE ARQUITETURA: Utiliza um <see cref="HashSet{T}"/> estático para garantir consultas em tempo constante O(1)
/// sem alocações em memória durante o loop de liquidação do holerite, eliminando <i>magic strings</i> espalhadas pelo motor.
/// </summary>
public static class TaxEventCodeCatalog
{
    private static readonly HashSet<string> _taxEventCode =
    [
        "5102", // INSS (Previdência Social)
        "5220", // IRRF (Imposto de Renda Retido na Fonte)
        "5250", // Pensão Alimentícia / Retenções Legais
        "9904", // Encargos Tributários Complementares
        "9905"  // Retenções Fiscais Específicas        
    ];

    /// <summary>
    /// Retorna a coleção imutável dos códigos tributários mapeados no ecossistema.
    /// </summary>
    public static IReadOnlyCollection<string> TaxEventCode => _taxEventCode;

    /// <summary>
    /// Verifica em tempo constante O(1) se o código de natureza tributária da rubrica
    /// exige tratamento fiscal diferenciado (truncamento na 2ª casa decimal via <c>EPayrollRoundingShape.Taxes</c>).
    /// </summary>
    /// <param name="taxEventCode">Código de 4 dígitos da natureza tributária da rubrica.</param>
    /// <returns><c>true</c> se o código pertencer ao catálogo tributário; caso contrário, <c>false</c>.</returns>
    public static bool IsTaxEventCode(string taxEventCode)
    {
        return _taxEventCode.Contains(taxEventCode);
    }
}
