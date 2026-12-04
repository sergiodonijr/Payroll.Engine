namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// Objeto de Parâmetros (Parameter Object) que centraliza o contexto unificado de processamento.
/// Fornece visibilidade holística e bidirecional do cenário atual da folha para as classes especialistas de cálculo.
/// </summary>
public class PayrollCalculationDataDto
{
    /// <summary>
    /// Metadados e parametrizações corporativas da empresa atual em processamento.
    /// </summary>
    public PayrollEnterpriseDto Enterprise { get; set; }

    /// <summary>
    /// Dados cadastrais e perfil contratual do funcionário avaliado no loop atual.
    /// </summary>    
    public PayrollEmployeeDto Employee { get; set; }

    /// <summary>
    /// Ponteiro de escopo para o holerite (demonstrativo) atual avaliado na iteração do loop.
    /// Atualizado dinamicamente pelo orquestrador para permitir acesso O(1) pelas classes filhas.
    /// </summary>
    public EmployeePaySlipDto EmployeePaySlip { get; set; }

    /// <summary>
    /// Demonstrativo completo de rubricas (holerite) do funcionário na competência.
    /// Permite que classes dependentes analisem e validem a existência de outros eventos 
    /// para resolução de precedência de bases de cálculo (ex: INSS, IRRF).
    /// </summary>    
    public List<EmployeePaySlipDto> ListEmployeePaySlip { get; set; }
}
