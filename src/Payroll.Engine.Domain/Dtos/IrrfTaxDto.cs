namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO que representa a tabela oficial do Imposto de Renda Retido na Fonte (IRRF) vigente em um determinado período.
/// NOTA DE ARQUITETURA (Versionamento Temporal): O controle de vigência via 'StartDate' e 'FinishDate' anulável 
/// assegura que o motor aplique exatamente as alíquotas e deduções legais ativas na data de pagamento (Regime de Caixa).
/// </summary>
public class IrrfTaxDto
{
    public int Id { get; set; }

    /// <summary>
    /// Data de início da vigência legal da tabela do Imposto de Renda.
    /// </summary>    
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Data de encerramento da vigência. Quando nula (null), indica que a tabela permanece ativa por tempo indeterminado.
    /// </summary>    
    public DateTime? FinishDate { get; set; }

    /// <summary>
    /// Valor fixo dedutível por dependente legal cadastrado no contrato do colaborador (Ex: R$ 189,59).
    /// </summary>    
    public decimal DependentDiscount { get; set; }

    /// <summary>
    /// Limite máximo permitido para deduções legais ou desconto simplificado mensal vigente na tabela.
    /// </summary>    
    public decimal DeductionLimit { get; set; }

    /// <summary>
    /// Coleção ordenada das faixas de tributação do IRRF. 
    /// Inicializada como vazia ([]) para prevenir 'NullReferenceException' durante a localização da faixa.
    /// </summary>    
    public List<IrrfTaxRangeDto> ListIrrfTaxRange { get; set; } = [];
}

public class IrrfTaxRangeDto
{
    public int Id { get; set; }
    public int IrrfTaxId { get; set; }

    /// <summary>
    /// Valor inicial (piso) da base líquida tributável para enquadramento na faixa.
    /// </summary>    
    public decimal StartValue { get; set; }

    /// <summary>
    /// Valor final (teto) da base líquida tributável para enquadramento na faixa.
    /// </summary>
    public decimal FinishValue { get; set; }

    /// <summary>
    /// Alíquota nominal aplicada sobre a base de cálculo líquida enquadrada neste intervalo.
    /// </summary>
    public decimal Tax { get; set; }

    /// <summary>
    /// Parcela fixa a deduzir do imposto apurado, utilizada para suavizar a transição entre as faixas de alíquota.
    /// </summary>    
    public decimal Deduction { get; set; }
}