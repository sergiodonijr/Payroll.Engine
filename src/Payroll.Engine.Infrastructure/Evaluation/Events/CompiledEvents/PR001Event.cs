namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents;

/// <summary>
/// Classe especialista e compilada responsável pela regra de negócio e computação 
/// do evento de Salário Base (PR001).
/// 
/// Base Salary
/// </summary>
public class PR001Event(string eventCode, PayrollCalculationDataDto payrollCalculationData)
    : EventClassCompiled(eventCode, payrollCalculationData), IEventClassCompiled
{
    private decimal EventClassReference { get; set; }
    private decimal EventClassValue { get; set; }
    private bool EventClassIsProcessed { get; set; }

    /// <summary>
    /// Executa a regra de cálculo do Salário Base discriminando o comportamento 
    /// contratual de funcionários mensalistas e horistas.
    /// </summary>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> com o resultado final do processamento.</returns>
    public override ReturnEventCalculatorDto Calculate()
    {

        switch (_employee.SalaryType)
        {
            case ESalaryType.Monthly:
                // Cenário 1: Funcionário Mensalista
                MonthlyCalculate();
                break;
            case ESalaryType.Hourly:
                // Cenário 2: Funcionário Horista            
                HourlyCalculate();
                break;
            default:
                // Cenário 3: Tipo de salário não reconhecido, sinaliza como não processado
                ResetPropertiesValue();
                break;
        }
        
        // Atualiza os valores finais na instância da classe base para retorno ao motor de cálculo
        SetReference(EventClassReference);
        SetValue(EventClassValue);
        SetIsProcessed(EventClassIsProcessed);

        // Retorna o DTO consolidado com referência, valor e status de processamento
        return EventCalculatorResult; 
    }

    /// <summary>
    /// Executa a rotina de apuração do Salário Base para o perfil de colaborador Mensalista.
    /// Resolve dias comerciais padrão (30) versus dias de calendário civil real sob demanda corporativa.
    /// </summary>
    private void MonthlyCalculate()
    {
        // Determina a referência do evento: se alterada manualmente, utiliza o valor informado; caso contrário, calcula com base na política da empresa
        EventClassReference = _paySlip.IsReferenceChanged
            ? _paySlip.EventReference
            : _enterprise.UsesAccountingMonth
                ? ConstantsPayroll.StandardDaysInMonth
                : DateTime.DaysInMonth(_enterprise.PaymentDate.Year, _enterprise.PaymentDate.Month);

        // Determina o valor do evento: se alterado manualmente, utiliza o valor informado; caso contrário, utiliza o salário base do empregado
        EventClassValue = _paySlip.IsValueChanged
            ? _paySlip.EventValue
            : _employee.BaseSalary;

        // Sinaliza que o evento foi processado com sucesso
        EventClassIsProcessed = true;
    }

    /// <summary>
    /// Executa a rotina de apuração do Salário Base para o perfil Horista, 
    /// utilizando a referência calculada ou informada como multiplicador direto do valor hora.
    /// </summary>
    private void HourlyCalculate()
    {
        //  Determina a referência do evento: se alterada manualmente, utiliza o valor informado; caso contrário, utiliza as horas contratuais do empregado  
        EventClassReference = _paySlip.IsReferenceChanged 
            ? _paySlip.EventReference
            : _employee.ContractualHours;

        // Determina o valor do evento: se alterado manualmente, utiliza o valor informado; caso contrário, calcula multiplicando o salário base pelo número de horas
        EventClassValue = _paySlip.IsValueChanged
            ? _paySlip.EventValue
            : _employee.BaseSalary * EventClassReference;    

        // Sinaliza que o evento foi processado com sucesso
        EventClassIsProcessed = true;
    }
}
