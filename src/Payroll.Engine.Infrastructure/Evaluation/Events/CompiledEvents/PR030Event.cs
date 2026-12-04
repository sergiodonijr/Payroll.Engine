namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents;

/// <summary>
/// Classe especialista compilada responsável pelo cálculo da rubrica de Férias Gozadas (PR030).
/// Integra-se à programação de férias da competência e utiliza o salário vigente (<see cref="VarCurrentSalary"/>) 
/// para apurar o valor proporcional aos dias de gozo.
/// </summary>
public class PR030Event(string eventCode, PayrollCalculationDataDto payrollCalculationData)
    : EventClassCompiled(eventCode, payrollCalculationData), IEventClassCompiled
{
    private decimal EventClassReference { get; set; }
    private decimal EventClassValue { get; set; }
    private bool EventClassIsProcessed { get; set; }

    /// <summary>
    /// Executa a apuração dos dias de gozo e do montante financeiro das férias na competência.
    /// </summary>
    public override ReturnEventCalculatorDto Calculate()
    {
        var vacationScheduleData = MockListVacationSchedule
            .GetDataVacationSchedule(_employee.EmployeeId, _enterprise.PaymentDate);
     
        // Se não há programação de férias na competência e nem lançamento manual de dias, encerra sem processar     
        if (vacationScheduleData is null)
        {
            ResetPropertiesValue();
            return EventCalculatorResult;        
        }

        // Determina a referência de dias de férias a ser utilizada no cálculo do valor bruto proporcional
        EventClassReference = _paySlip.IsReferenceChanged
            ? _paySlip.EventReference
            : vacationScheduleData.LeaveDay;

        // Calcula o valor bruto proporcional das férias com base no salário vigente e no divisor comercial padrão (30 dias)
        EventClassValue = GetValueVacation(EventClassReference);

        // Atualiza o estado do lançamento do holerite com os resultados do cálculo
        SetReference(EventClassReference);
        SetValue(EventClassValue);
        SetIsProcessed(true);

        // Retorna o resultado do cálculo encapsulado em um DTO
        return EventCalculatorResult; 
    }

    /// <summary>
    /// Calcula o valor bruto proporcional das férias com base no salário vigente e no divisor comercial padrão (30 dias).
    /// </summary>
    private decimal GetValueVacation(decimal valueReference)
    {
        if (_paySlip.IsValueChanged)
        {
            return _paySlip.EventValue;
        }

        //TODO: Obtém o salário vigente do colaborador a partir da variável de contexto <see cref="VarCurrentSalary"/>
        // var valueBaseSalary = new VarCurrentSalary(nameof(EPayrollVariableCode.VarCurrentSalary), _payrollCalculationData)
        //     .Calculate()
        //     .Value;

        var valueBaseSalary = 3000.00m; // Valor fixo para fins de teste, substitua pela lógica real de obtenção do salário vigente
        // Calcula o valor proporcional das férias com base no salário vigente e no divisor comercial padrão (30 dias)
        return valueBaseSalary / ConstantsPayroll.StandardDaysInMonth * valueReference;
    }
}
