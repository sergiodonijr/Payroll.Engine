namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Supertipo de Camada (Layer Supertype) e Fachada de Auto-Roteamento (Self-Proxy) que centraliza
/// o ciclo de vida, a padronização de arredondamento e a ativação fabril das rubricas compiladas (<see cref="ECalculationType.ClassCompiled"/>).
/// </summary>
/// <remarks>
/// Pode ser instanciada diretamente pelo motor como Fachada de execução ou herdada pelas classes
/// especialistas concretas (<c>PR001Event</c>, <c>DE015Event</c>, etc.) para compartilhamento seguro de contexto.
/// </remarks>
public class EventClassCompiled(
    string eventCode, 
    PayrollCalculationDataDto payrollCalculationData)
     : IEventClassCompiled
{
    protected readonly string _eventCode = eventCode;
    protected readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    protected readonly PayrollEnterpriseDto _enterprise = payrollCalculationData.Enterprise ?? throw new ArgumentNullException(nameof(payrollCalculationData.Enterprise));
    protected readonly PayrollEmployeeDto _employee = payrollCalculationData.Employee ?? throw new ArgumentNullException(nameof(payrollCalculationData.Employee));    
    protected readonly EmployeePaySlipDto _paySlip = payrollCalculationData.EmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.EmployeePaySlip));
    protected readonly List<EmployeePaySlipDto> _listPaySlipEmployee = payrollCalculationData.ListEmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.ListEmployeePaySlip));
    public decimal Reference { get; private set; }
    public decimal Value { get; private set; }
    public bool IsProcessed { get; private set; }
    public ReturnEventCalculatorDto EventCalculatorResult { get; set; } = new ();

    /// <summary>
    /// Atribui a referência quantitativa da rubrica aplicando o arredondamento padrão oficial.
    /// </summary>
    public void SetReference(decimal value)
    {
        Reference = HelperPayrollCalculation.PayrollRoundValue(value);
        EventCalculatorResult.Reference = Reference;
    }

    /// <summary>
    /// Atribui o valor financeiro da rubrica aplicando automaticamente a regra de arredondamento contábil
    /// ou truncamento fiscal conforme o mapeamento tributário (<see cref="TaxEventCodeCatalog"/>).
    /// </summary>
    public void SetValue(decimal value)
    {
        Value = HelperPayrollCalculation.PayrollRoundValue(value,  GetRoundingShape(this, _eventCode));
        EventCalculatorResult.Value = Value;
    }

    /// <summary>
    /// Sinaliza se a rubrica foi liquidada com sucesso no pipeline atual.
    /// </summary>
    public void SetIsProcessed(bool value)
    {
        IsProcessed = value;
        EventCalculatorResult.IsProcessed = IsProcessed;
    }    

    /// <summary>
    /// Abstração da rotina de cálculo. Deve ser sobrescrita pelas classes concretas de eventos.
    /// </summary>
    public virtual ReturnEventCalculatorDto Calculate()
    {
        return new ReturnEventCalculatorDto();        
    }

    /// <summary>
    /// Executa o reset dos acumuladores internos de estado da rubrica antes do cálculo,
    /// prevenindo contaminação de estado residual (Dirty State) entre colaboradores.
    /// </summary>
    public void ResetPropertiesValue()
    {
        Reference = 0m;
        Value = 0m;
        IsProcessed = false;

        EventCalculatorResult.Reference = Reference;
        EventCalculatorResult.Value = Value;
        EventCalculatorResult.IsProcessed = IsProcessed;        
    }

    /// <summary>
    /// Resolve de forma centralizada o valor computado para uso inline por tokens interpretados em fórmulas.
    /// Identifica se a expressão demanda a dimensão quantitativa (Referência/Sufixo <c>R</c>) ou financeira (Valor) da rubrica.
    /// </summary>
    public decimal GetEventValue()
    {
        // Extrai o código do evento puro removendo sufixos de fórmulas (ex: transforma "PR001R" em "PR001")
        string eventCode = _eventCode[..ConstantsPayroll.MaskPayrollEvent.Length];
        bool isReferenceEvent = UtilsPayroll.IsPayrollEventReference(_eventCode);

        if (!isReferenceEvent && eventCode.Length > ConstantsPayroll.MaskPayrollEvent.Length)
        {
            throw new Exception($"{eventCode}: Event not found!");
        }

        // Dispara o pipeline de resolução polimórfica para calcular o evento alvo
        ReturnEventCalculatorDto eventCalculatorResult = EventCalculation(eventCode);

        return isReferenceEvent 
                    ? eventCalculatorResult.Reference 
                    : eventCalculatorResult.Value;        
    }

    // /// <summary>
    // /// Recupera o snapshot financeiro imutável processado pelo evento, servindo como ponto 
    // /// de entrada unificado para o orquestrador externo.
    // /// </summary>
    public ReturnEventCalculatorDto GetEventCalculatorResult()
    {
        string eventCode = _eventCode[..ConstantsPayroll.MaskPayrollEvent.Length];

        return EventCalculation(eventCode);
    }

    /// <summary>
    /// Encapsula a infraestrutura de ativação fabril e aciona a esteira isolada de cálculo.
    /// </summary>
    private ReturnEventCalculatorDto EventCalculation(string eventCode)
    {        
        IEventClassCompiled eventClassCompiled = CreateInstanceEventClassCompiled(eventCode);

        if (eventClassCompiled is null)
        {
            throw new Exception($"{_eventCode}: Event not found!");
        }

        // Delega para o avaliador estático que gerencia o ciclo computacional da rubrica
        return EventClassCompiledCalculator.CalculatorClassCompiled(eventClassCompiled);
    }

    /// <summary>
    /// Conversor léxico que transforma o token de texto bruto em um Enum tipado e aciona a infraestrutura da fábrica.
    /// </summary>
    private IEventClassCompiled CreateInstanceEventClassCompiled(string eventCode)
    {        
        var eventEnum = PayrollEvent.ParseEventCode(eventCode);

        // Ativa a ponte aninhada que expõe o método protegido da esteira de fabricação corporativa
        var factoryEventClassCompiled = new AccessibleFactoryEventClassCompiled(eventEnum, _payrollCalculationData);
        IEventClassCompiled eventInstance = factoryEventClassCompiled.CreateInstance();
        
        return eventInstance;
    }

    /// <summary>
    /// Classe aninhada selada que atua como um Adaptador de Escopo (Scope Adapter).
    /// Habilita a visibilidade do método protegido da fábrica estrita exclusivamente para o motor interno da Fachada.
    /// </summary>
    private sealed class AccessibleFactoryEventClassCompiled(
        EPayrollEventCode eventEnum, PayrollCalculationDataDto payrollCalculationData)
        : FactoryEventClassCompiled(eventEnum, payrollCalculationData)
    {
        public IEventClassCompiled CreateInstance() => GetInstanceEventClassCompiled();
    }    
    
    /// <summary>
    /// Determina a estratégia de arredondamento (Padrão Contábil vs. Truncamento Tributário)
    /// consultando o catálogo fiscal em tempo constante O(1).
    /// </summary>
    public static EPayrollRoundingShape GetRoundingShape(EventClassCompiled eventClassCompiled, string eventCodeReported)
    {
        var payrollRoundingShape = EPayrollRoundingShape.Standard;

        var eventEnterprise = eventClassCompiled._enterprise.ListPayrollEvent
            .FirstOrDefault(w => w.EventCode == eventCodeReported);

        if (eventEnterprise is not null && TaxEventCodeCatalog.IsTaxEventCode(eventEnterprise.TaxEventCode))
        {
            payrollRoundingShape = EPayrollRoundingShape.Taxes;
        }

        return payrollRoundingShape;
    }
} 
