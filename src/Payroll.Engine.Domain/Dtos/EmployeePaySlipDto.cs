namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO que representa o estado físico e financeiro de uma rubrica/evento no holerite do trabalhador.
/// NOTA DE ARQUITETURA: Este modelo atua como a memória de cálculo do motor de fórmulas. Ele consolidou o campo 
/// 'EventValue' como não-nulável (decimal puro) garantindo alocação previsível no loop de alta volumetria.
/// </summary>
public class EmployeePaySlipDto
{
    public int EnterpriseId { get; set; }
    public int EmployeeId { get; set; }
    
    /// <summary>
    /// Mês/Ano de referência do processamento (Ex: MM/AAAA).
    /// Sempre armazenado como o primeiro dia do mês para padronização de consultas e comparações.
    /// </summary>
    public DateTime ReferenceDate { get; set; }

    /// <summary>
    /// Indica o modo de geração da folha de pagamento (Ex: Normal, Rescisão, Adiantamento, Complementar).
    /// </summary>
    public EPayrollGenerationMode PayrollGenerationMode { get; set; }

    /// <summary>
    /// Código do evento/rubrica (Ex: PR001, PR002, PR003 etc). Este campo é a chave primária para o motor de fórmulas.
    /// </summary>
    public string EventCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Descrição textual do evento/rubrica (Ex: Salário Base, Horas Extras, INSS, IRRF etc).
    /// NOTA DE NEGÓCIO: Este campo é utilizado para exibição em relatórios e logs, mas não deve ser utilizado como chave de negócio para cálculos.
    /// </summary>
    public string EventDescription { get; set; } = string.Empty;
    
    /// <summary>
    /// Indica o tipo de evento/rubrica (Ex: Provento, Desconto, Encargo, Benefício).
    /// </summary>
    public EEventType EventType { get; set; }

    /// <summary>
    /// Armazena o indexador quantitativo utilizado para o cálculo (Ex: 220.00 horas, 30.00 dias, 5.00 unidades).
    /// </summary>
    public decimal EventReference { get; set; }

    /// <summary>
    /// O resultado financeiro final liquidado para o evento. 
    /// Protegido contra nulidades para assegurar precisão aritmética contábil.
    /// </summary>
    public decimal EventValue { get; set; }

    /// <summary>
    /// Flag que indica se o evento possui incidência INSS).
    /// </summary>
    public bool HasINSS { get; set; }

    /// <summary>
    /// Flag que indica se o evento possui incidência IRRF).
    /// </summary>
    public bool HasIRRF { get; set; }

    /// <summary>
    /// Flag que indica se o evento possui incidência FGTS).
    /// </summary>
    public bool HasFGTS { get; set; }  

    /// <summary>
    /// Flag que indica se o evento possui incidência tributária ou trabalhista (Ex: IRRF, INSS, FGTS).
    /// NOTA DE NEGÓCIO: Determina se esta rubrica compõe as bases de cálculo dos encargos e impostos da folha.
    /// </summary>
    public bool IsIncidenceBase { get; set; }

    /// <summary>
    /// Sinaliza se a referência do evento (horas, dias, unidades) foi modificada ou forçada manualmente pelo usuário na interface.
    /// Quando <c>true</c>, blinda o campo contra recalculos automáticos do motor de parsing.
    /// </summary>
    public bool IsReferenceChanged { get; set; }

    /// <summary>
    /// Sinaliza se o valor financeiro final do evento foi alterado ou forçado manualmente pelo usuário na interface.
    /// Permite diferenciar um valor populado por integrações prévias de uma decisão explícita do operador.
    /// </summary>
    public bool IsValueChanged { get; set; }
    
    /// <summary>
    /// Indica se o evento já passou pelo pipeline de processamento do <see cref="PayrollCalculator"/> na competência atual.
    /// Utilizado para controle de ciclo de vida e auditoria interna do motor.
    /// </summary>
    public bool IsProcessed { get; set; }
}
