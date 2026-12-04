using Payroll.Engine.Application.Interfaces;
using Payroll.Engine.Domain.Dtos;

namespace Payroll.Engine.Application.UseCases;

/// <summary>
/// Caso de Uso responsável por orquestrar a execução do cálculo da folha de pagamento.
/// Atua como fronteira de entrada da camada de Aplicação, desacoplando a camada de apresentação/API 
/// dos detalhes internos do motor de avaliação (Infrastructure).
/// </summary>
public sealed class CalculatePayrollUseCase(IPayrollCalculator payrollCalculator)
{
    private readonly IPayrollCalculator _payrollCalculator = payrollCalculator 
        ?? throw new ArgumentNullException(nameof(payrollCalculator));

    /// <summary>
    /// Dispara o processamento do lote de holerites e retorna os eventos liquidados.
    /// </summary>
    public List<EmployeePaySlipDto> Execute()
    {
        return _payrollCalculator.Calculate();
    }
}