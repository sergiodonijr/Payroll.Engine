namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Orquestrador central de cálculo de rubricas individuais do holerite.
/// Atua como roteador polimórfico entre estratégias compiladas (<see cref="ECalculationType.ClassCompiled"/>),
/// avaliação dinâmica de fórmulas (<see cref="ECalculationType.Formula"/>) e lançamentos diretos (<see cref="ECalculationType.NoFormula"/>).
/// </summary>
public class EventCalculator(
    string eventCode,
    EmployeePaySlipDto paySlip,
    PayrollCalculationDataDto payrollCalculationData) : IEventCalculator
{
    private readonly string _eventCode = eventCode;
    private readonly EmployeePaySlipDto _paySlip = paySlip ?? throw new ArgumentNullException(nameof(paySlip));
    private readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    private readonly PayrollEnterpriseDto _enterprise = payrollCalculationData.Enterprise;
    private readonly PayrollEmployeeDto _employee = payrollCalculationData.Employee;
    private readonly List<EmployeePaySlipDto> _listPaySlipEmployee = payrollCalculationData.ListEmployeePaySlip;
    private PayrollEvent EventEnterprise { get; set; }
    private ReturnEventCalculatorDto ReturnEventCalculator { get; set; } = new ReturnEventCalculatorDto();

    /// <summary>
    /// Executa o pipeline de apuração da rubrica aplicando guarda antecipada (Short-Circuit) para inputs manuais,
    /// roteamento por tipo de cálculo, multiplicação por bases quantitativas e arredondamento contábil final.
    /// </summary>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> consolidado com referência, valor e status de processamento.</returns>
    public ReturnEventCalculatorDto Calculate()
    {
        Console.WriteLine($"=== CALCULATING EVENT { _eventCode } FOR EMPLOYEE { _employee.EmployeeId } ===");

        EventEnterprise = _enterprise.ListPayrollEvent
            .Where(w => w.EventCode == _eventCode)
            .FirstOrDefault();

        // Fast-Fail: se a rubrica não existir no catálogo da empresa, retorna IsProcessed = false para auditoria
        if (EventEnterprise is null)
        {
            return ReturnEventCalculator;
        }

        // Guarda Antecipada (State Tracking): preserva valores fixados manualmente ou eventos sem fórmula
        if (EventEnterprise.CalculationType == ECalculationType.NoFormula || (_paySlip.IsReferenceChanged && _paySlip.IsValueChanged))
        {
            Console.WriteLine($"=== SKIPPING CALCULATION FOR EVENT { _eventCode } FOR EMPLOYEE { _employee.EmployeeId } ===");

            ReturnEventCalculator.Reference = HelperPayrollCalculation.PayrollRoundValue(_paySlip.EventReference);
            ReturnEventCalculator.Value = HelperPayrollCalculation.PayrollRoundValue(_paySlip.EventValue);
            ReturnEventCalculator.IsProcessed = true;

            return ReturnEventCalculator;
        }

        // Roteamento central das estratégias de cálculo do motor
        switch (EventEnterprise.CalculationType)
        {
            case ECalculationType.ClassCompiled:
                ExecuteCompiledCalculation();
                break;

            case ECalculationType.Formula:
                ExecuteFormulaCalculation();
                break;

            default:                
                NoProcessedEvent();
                break;
        }

        if (!_paySlip.IsValueChanged && ReturnEventCalculator.IsProcessed)
        {            
            bool isCalculationBaseWithReference = EventCalculationBaseReferenceCatalog
                .IsReferenceCalculationBase(EventEnterprise.CalculationBase);

            if (isCalculationBaseWithReference)
            {
                ReturnEventCalculator.Value *= ReturnEventCalculator.Reference;
            }
            
            ReturnEventCalculator.Value = HelperPayrollCalculation
                .PayrollRoundValue(ReturnEventCalculator.Value);
        }

        return ReturnEventCalculator;
    }

    /// <summary>
    /// Orquestra a execução de lógicas de negócio nativas e fortemente tipadas (<see cref="ECalculationType.ClassCompiled"/>).
    /// Abstrai o acionamento da fábrica especializada, capturando o snapshot de resultado 
    /// processado através do ponto de entrada unificado da supertipo de camada.
    /// </summary>
    private void ExecuteCompiledCalculation()
    {
        Console.WriteLine($"=== EXECUTING COMPILED CALCULATION FOR EVENT { _eventCode } FOR EMPLOYEE { _employee.EmployeeId } ===");

        // Instancia a fachada do ciclo de vida passando o token e o Parameter Object de contexto
        var eventClassCompiled = new EventClassCompiled(_eventCode, _payrollCalculationData);

        // Coleta o resultado financeiro imutável e o estado de processamento resolvidos pela classe filha
        ReturnEventCalculator = eventClassCompiled.GetEventCalculatorResult();
    }    

    private void ExecuteFormulaCalculation()
    {
        Console.WriteLine($"=== EXECUTING FORMULA CALCULATION FOR EVENT { _eventCode } FOR EMPLOYEE { _employee.EmployeeId } ==="); 

        ReturnEventCalculator.Reference = _paySlip.IsReferenceChanged 
            ? _paySlip.EventReference 
            : 0m; 

        ReturnEventCalculator.Value = _paySlip.IsValueChanged
            ? _paySlip.EventValue
            : GetFormulaValue();

        ReturnEventCalculator.IsProcessed = true;
    }    

    private void NoProcessedEvent()
    {
        Console.WriteLine($"=== NO CALCULATION FOR EVENT { _eventCode } FOR EMPLOYEE { _employee.EmployeeId } ===");
        
        ReturnEventCalculator.Reference = _paySlip.EventReference;
        ReturnEventCalculator.Value = _paySlip.EventValue;
        ReturnEventCalculator.IsProcessed = false;        
    }

    private decimal GetFormulaValue()
    {
        //TODO: MathEvalPayrollEvent mathEvalPayrollEvent = new (_payrollCalculationData);
        //TODO: decimal resultValueCalculated = mathEvalPayrollEvent.Calculate(EventEnterprise!.Formula);        

        //TODO: return resultValueCalculated;
        return 0m;
    }    
}
