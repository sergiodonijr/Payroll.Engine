using FluentAssertions;
using Moq;
using Payroll.Engine.Application.Interfaces;
using Payroll.Engine.Application.UseCases;
using Payroll.Engine.Domain.Dtos;
using Payroll.Engine.Domain.Utils;
using Payroll.Engine.Infrastructure.Evaluation;
using static Payroll.Engine.Domain.Enums.PayrollEventEnum;

namespace Payroll.Engine.Tests;

/// <summary>
/// Valida tanto a orquestração do caso de uso (CalculatePayrollUseCase com Moq) quanto a liquidação completa ponta a ponta (PayrollCalculator com DataLoad), 
/// conferindo impostos, bases acumuladoras e o isolamento da ocorrência não processada (ID001).
/// </summary>
public class PayrollPipelineTests
{
    [Fact]
    public void CalculatePayrollUseCase_ShouldDelegateExecutionToPayrollCalculatorContract()
    {
        // Arrange
        var expectedSlips = new List<EmployeePaySlipDto>
        {
            new() { EnterpriseId = 1, EmployeeId = 1, EventCode = nameof(EPayrollEventCode.PR001), EventValue = 5000m, IsProcessed = true }
        };

        var calculatorMock = new Mock<IPayrollCalculator>();
        calculatorMock.Setup(c => c.Calculate()).Returns(expectedSlips);

        var useCase = new CalculatePayrollUseCase(calculatorMock.Object);

        // Act
        var result = useCase.Execute();

        // Assert
        result.Should().BeEquivalentTo(expectedSlips);
        calculatorMock.Verify(c => c.Calculate(), Times.Once);
    }

    [Fact]
    public void PayrollCalculator_EndToEndPipeline_ShouldLiquidateAllValidEventsAndIsolateUnprocessedOccurrences()
    {
        // Arrange
        var enterprise = DataLoad.DefaultDataPayrollEnterpriseDto();
        var employees = DataLoad.DefaultDataListPayrollEmployeeDto();
        var paySlips = DataLoad.DefaultDataListEmployeePaySlipDto();

        var calculator = new PayrollCalculator(enterprise, employees, paySlips);
        var useCase = new CalculatePayrollUseCase(calculator);

        // Act
        var calculated = useCase.Execute();

        // Assert - Colaborador 1 (Mensalista + Hora Sexagesimal 10,15 + Férias + Bônus Condicional)
        var emp1Slips = calculated.Where(p => p.EmployeeId == 1).ToList();
        emp1Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.PR002)).EventReference.Should().Be(10.15m);
        emp1Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.PR002)).EventValue.Should().Be(349.42m);
        emp1Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.DE015)).EventValue.Should().Be(837.78m);
        emp1Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.DE018)).EventValue.Should().Be(329.27m);
        emp1Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.IN001)).EventValue.Should().Be(10442.50m);

        // Assert - Colaborador 2 (Horista + Ocorrência não processada ID001 isolada)
        var emp2Slips = calculated.Where(p => p.EmployeeId == 2).ToList();
        emp2Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.PR003)).EventReference.Should().Be(5.30m);
        emp2Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.PR003)).EventValue.Should().Be(487.41m);
        emp2Slips.Single(e => e.EventCode == nameof(EPayrollEventCode.ID001)).IsProcessed.Should().BeFalse();
    }
}
