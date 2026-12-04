namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO que representa a tabela oficial de contribuição previdenciária (INSS) vigente em um determinado período.
/// NOTA DE ARQUITETURA (Versionamento Temporal): O controle de vigência via 'StartDate' e 'FinishDate' anulável 
/// permite que o motor processe folhas retroativas, complementares ou rescisões aplicando exatamente a 
/// legislação tributária ativa na data de referência, sem necessidade de alterar regras compiladas.
/// </summary>
public class InssTaxDto
{
    public int Id { get; set; }
    /// <summary>
    /// Data de início da vigência legal da tabela previdenciária.
    /// </summary>    
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Data de encerramento da vigência. Quando nula (null), indica que a tabela permanece ativa por tempo indeterminado.
    /// </summary>
    public DateTime? FinishDate { get; set; }

    /// <summary>
    /// Piso salarial nacional vigente no período, utilizado como parâmetro de validação e limite mínimo.
    /// </summary>    
    public decimal MinimumSalary { get; set; }

    /// <summary>
    /// Coleção ordenada das faixas progressivas de tributação. 
    /// Inicializada como vazia ([]) para prevenir 'NullReferenceException' durante varreduras de cálculo.
    /// </summary>    
    public List<InssTaxRangeDto> ListInssTaxRange { get; set; } = [];
}

/// <summary>
/// Representa um degrau salarial específico dentro da tabela progressiva do INSS.
/// Permite o cálculo fatiado por faixa até atingir o teto máximo de contribuição.
/// </summary>
public class InssTaxRangeDto
{
    public int Id { get; set; }
    public int InssTaxId { get; set; }

    /// <summary>
    /// Valor inicial (piso) da faixa salarial para incidência da alíquota.
    /// </summary>    
    public decimal StartValue { get; set; }

    /// <summary>
    /// Valor final (teto) da faixa salarial. O maior valor da última faixa determina o teto máximo do INSS.
    /// </summary>    
    public decimal FinishValue { get; set; }

    /// <summary>
    /// Alíquota nominal aplicada exclusivamente sobre a parcela do salário contida neste intervalo.
    /// </summary>    
    public decimal Tax { get; set; }
}