namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO que transporta as parametrizações corporativas e fiscais da Empresa.
/// NOTA DE ARQUITETURA: Modelo intencionalmente reduzido para a PoC, isolando estritamente 
/// as flags de comportamento exigidas pelo motor de cálculo, mitigando o acoplamento com 
/// a entidade rica de produção.
/// </summary>
public class PayrollEnterpriseDto
{
    public int EnterpriseId { get; set; }

    /// <summary>
    /// Determina se o cálculo deve seguir a competência comercial (calendário: quantidades de dias reais no mês) 
    /// ou o fechamento contábil padrão (30 dias fixos). Impacta diretamente o comportamento de proporcionalização do motor.
    /// </summary>
    public bool UsesAccountingMonth { get; set; }

    /// <summary>
    /// Alíquota/Taxa base para o cálculo automático do adiantamento salarial mensal de forma geral na empresa.
    /// NOTA DE NEGÓCIO: Se o valor for igual a zero, indica que a empresa não gera adiantamento por padrão. 
    /// Este valor funciona como fallback caso o contrato do funcionário não possua um percentual customizado (sobreposição).
    /// </summary>
    public decimal GeneralAdvanceRate { get; set; }

    /// <summary>
    /// Contexto de execução e processamento atual (Mensal, Adiantamento, Férias, Rescisão).
    /// Funciona como chave de roteamento polimórfico nas fábricas de estratégias de cálculo.
    /// </summary>
    public EPayrollGenerationMode PayrollGenerationMode { get; set; }    

    /// <summary>
    /// Data prevista para o depósito do crédito. Utilizada em regras de transição de tabelas 
    /// progressivas e validações de competência fiscal/trabalhista.
    /// </summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// Determina se a visualização da base de cálculo deve ser exibida em horas ou em dias.
    /// </summary>
    public bool CalculationBaseHourlyDisplayInHour { get; set; }
    
    /// <summary>
    /// Determina a alíquota do depósito do FGTS.
    /// </summary>
    public decimal FgtsDepositRate  { get; set; }

    /// <summary>
    /// Coleção em cache local de eventos de folha parametrizados para a empresa.
    /// Injetado para mitigar consultas repetitivas de I/O em loops massivos de cálculo.
    /// </summary>
    public List<PayrollEvent> ListPayrollEvent { get; set; } = [];

    /// <summary>
    /// Cache inline das variáveis globais da empresa, substituindo dicionários genéricos por tipagem forte.
    /// </summary>
    public List<PayrollVariable> ListPayrollVariable { get; set; } = [];    
}
