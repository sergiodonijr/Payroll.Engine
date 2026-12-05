using FluentAssertions;
using Payroll.Engine.Domain.Dtos;
using Payroll.Engine.Domain.Entities;
using Payroll.Engine.Domain.Helpers;
using Payroll.Engine.Domain.Utils;
using Payroll.Engine.Infrastructure.Evaluation;
using static Payroll.Engine.Domain.Enums.PayrollEventEnum;
using static Payroll.Engine.Domain.Enums.PayrollGenerationEnum;

namespace Payroll.Engine.Tests;

/// <summary>
/// Valida a avaliação dinâmica de fórmulas com condicional if, resolução de referência quantitativa com sufixo R (PR001R) e o disparo do Circuit Breaker 
/// (TimeoutException) ao detectar referências cíclicas infinitas.
/// </summary>
public class MathEvalResilienceTests
{
    [Fact]
    public void Calculate_WhenFormulaUsesEventReferenceSuffixAndConditional_ShouldResolveCorrectly()
    {
        // Arrange
        var enterprise = DataLoad.DefaultDataPayrollEnterpriseDto();
        var employee = DataLoad.DefaultDataListPayrollEmployeeDto().First(e => e.EmployeeId == 1);
        var paySlips = DataLoad.DefaultDataListEmployeePaySlipDto()
            .Where(p => p.EmployeeId == 1)
            .ToList();

        var paySlipPR001 = paySlips.First(p => p.EventCode == nameof(EPayrollEventCode.PR001));
        paySlipPR001.EventReference = 2m; // Fixa explicitamente 2 dias para isolar o teste unitário

        var context = new PayrollCalculationDataDto
        {
            Enterprise = enterprise,
            Employee = employee,
            ListEmployeePaySlip = paySlips,
            EmployeePaySlip = paySlipPR001
        };

        var mathEval = new MathEvalPayrollEvent(context);
        string formula = "(if(PR001R <> 0, VarCurrentSalary / PR001R, 0)) * VarReportedReference";

        // Act
        decimal rawResult = mathEval.Calculate(formula);
        decimal roundedResult = HelperPayrollCalculation.PayrollRoundValue(rawResult);

        // Assert (5000.29 / 30 * 2 = 333.3526... -> 333.35)
        roundedResult.Should().Be(333.35m);
    }

    [Fact]
    public void GetFormula_WhenCyclicReferenceExists_ShouldTriggerCircuitBreakerAndAbortExecution()
    {
        // Arrange: Cria ciclo infinito onde PR002 aponta para PR003 e PR003 aponta para PR002
        var enterprise = new PayrollEnterpriseDto
        {
            EnterpriseId = 1,
            PaymentDate = new DateTime(2026, 11, 5),
            PayrollGenerationMode = EPayrollGenerationMode.Monthly,
            ListPayrollEvent =
            [
                new PayrollEvent(nameof(EPayrollEventCode.PR002))
                {
                    Description = "Cyclic A",
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.Formula,
                    CalculationBase = ECalculationBase.Value,
                    Formula = nameof(EPayrollEventCode.PR003)
                },
                new PayrollEvent(nameof(EPayrollEventCode.PR003))
                {
                    Description = "Cyclic B",
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.Formula,
                    CalculationBase = ECalculationBase.Value,
                    Formula = nameof(EPayrollEventCode.PR002)
                }
            ]
        };

        var context = new PayrollCalculationDataDto
        {
            Enterprise = enterprise,
            Employee = new PayrollEmployeeDto { EnterpriseId = 1, EmployeeId = 1 },
            EmployeePaySlip = new EmployeePaySlipDto(),            
            ListEmployeePaySlip = []
        };

        var mathEval = new MathEvalPayrollEvent(context);

        // Act
        Action act = () => mathEval.GetFormula(nameof(EPayrollEventCode.PR002));

        // Assert
        act.Should().Throw<TimeoutException>()
           .WithMessage("*Circuit Breaker triggered*");
    }
}
