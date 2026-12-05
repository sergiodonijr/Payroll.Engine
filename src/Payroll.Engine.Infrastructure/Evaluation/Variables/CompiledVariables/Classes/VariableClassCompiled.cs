using System.Text.RegularExpressions;

namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

/// <summary>
/// Supertipo de Camada (Layer Supertype) abstrato que centraliza o comportamento base
/// e gerencia as convenções comuns de ciclo de vida para todas as classes especializadas (ClassCompiled).
/// </summary>
/// <remarks>
/// Construtor protegido para garantir o acoplamento estrito via herança polimórfica.
/// </remarks>
public class VariableClassCompiled(
    string variableCode, 
    PayrollCalculationDataDto payrollCalculationData)
     : IVariableClassCompiled
{
    protected readonly string _variableCode = variableCode;
    protected readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    protected readonly PayrollEnterpriseDto _enterprise = payrollCalculationData.Enterprise ?? throw new ArgumentNullException(nameof(payrollCalculationData.Enterprise));
    protected readonly PayrollEmployeeDto _employee = payrollCalculationData.Employee ?? throw new ArgumentNullException(nameof(payrollCalculationData.Employee));    
    protected readonly EmployeePaySlipDto _paySlip = payrollCalculationData.EmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.EmployeePaySlip));
    protected readonly List<EmployeePaySlipDto> _listPaySlipEmployee = payrollCalculationData.ListEmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.ListEmployeePaySlip));
    public decimal Value { get; private set; }
    public ReturnVariableCalculatorDto VariableCalculatorResult { get; set; } = new ();

    public void SetValue(decimal value)
    {
        Value = HelperPayrollCalculation.PayrollRoundValue(value);
        VariableCalculatorResult.Value = Value;
    }

    /// <summary>
    /// Abstração da rotina de cálculo. Deve ser sobrescrita pelas classes concretas da variável.
    /// </summary>
    public virtual ReturnVariableCalculatorDto Calculate()
    {
        // Implementação inicial para validação segura do pipeline de dados
        return new ReturnVariableCalculatorDto();        
    }

    /// <summary>
    /// Executa o reset dos acumuladores internos de estado da variável antes do re-cálculo.
    /// </summary>
    public void ResetPropertiesValue()
    {
        Value = 0m;
        VariableCalculatorResult.Value = Value;
    }

    /// <summary>
    /// Resolve de forma centralizada o valor computado para uso inline por tokens interpretados em fórmulas.
    /// Identifica se a expressão demanda financeira (Valor) da variável.
    /// </summary>
    /// <remarks>
    /// Executa o fatiamento (Slice) da string do token baseado na máscara regulamentar de tamanho fixo do sistema.
    /// </remarks>
    public decimal GetVariableValue()
    {
        if (!Regex.IsMatch(_variableCode, ConstantsPayroll.RegexPayrollVariableExact))
        {
            throw new ArgumentException($"{_variableCode}: Invalid payroll variable format!", nameof(_variableCode));
        }

        // Dispara o pipeline de resolução polimórfica para calcular a variável alvo
        ReturnVariableCalculatorDto variableCalculatorResult = VariableCalculation(_variableCode);

        return variableCalculatorResult.Value; 
    }

    /// <summary>
    /// Recupera o snapshot financeiro imutável processado pela variável, servindo como ponto 
    /// de entrada unificado para o orquestrador externo.
    /// </summary>
    public ReturnVariableCalculatorDto GetVariableCalculatorResult()
    {
        return VariableCalculation(_variableCode);
    }

    /// <summary>
    /// Encapsula a infraestrutura de ativação fabril e aciona a esteira isolada de cálculo.
    /// </summary>
    private ReturnVariableCalculatorDto VariableCalculation(string variableCode)
    {        
        IVariableClassCompiled variableClassCompiled = CreateInstanceVariableClassCompiled(variableCode);

        if (variableClassCompiled is null)
        {
            throw new Exception($"{_variableCode}: Variable not found!");
        }

        // Delega para o avaliador estático que gerencia o ciclo computacional da variável
        return VariableClassCompiledCalculator.CalculatorClassCompiled(variableClassCompiled);
    }

    /// <summary>
    /// Conversor léxico que transforma o token de texto bruto em um Enum tipado e aciona a infraestrutura da fábrica.
    /// </summary>
    private IVariableClassCompiled CreateInstanceVariableClassCompiled(string variableCode)
    {        
        var variableEnum = PayrollVariable.ParseVariableCode(variableCode);

        // Ativa a ponte aninhada que expõe o método protegido da esteira de fabricação corporativa
        var factoryVariableClassCompiled = new AccessibleFactoryVariableClassCompiled(variableEnum, _payrollCalculationData);
        IVariableClassCompiled variableInstance = factoryVariableClassCompiled.CreateInstance();
        
        return variableInstance;
    }

    /// <summary>
    /// Classe aninhada selada que atua como um Adaptador de Escopo (Scope Adapter).
    /// Habilita a visibilidade do método protegido da fábrica estrita exclusivamente para o motor interno da Fachada.
    /// </summary>
    private sealed class AccessibleFactoryVariableClassCompiled(
        PayrollVariableEnum.EPayrollVariableCode variableEnum, PayrollCalculationDataDto payrollCalculationData)
        : FactoryVariableClassCompiled(variableEnum, payrollCalculationData)
    {
        public IVariableClassCompiled CreateInstance() => GetInstanceVariableClassCompiled();
    }
}
