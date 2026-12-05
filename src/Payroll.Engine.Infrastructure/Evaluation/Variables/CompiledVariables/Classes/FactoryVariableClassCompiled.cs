namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

/// <summary>
/// Implementação concreta e especializada do catálogo fabril de variáveis corporativas.
/// Centraliza o mapeamento lógico e a instanciação física das classes de cálculo compiladas.
/// </summary>
/// <param name="variableCode">Código fortemente tipado da variável a ser gerenciada.</param>
public class FactoryVariableClassCompiled(EPayrollVariableCode variableCode, PayrollCalculationDataDto payrollCalculationData) 
    : BaseFactoryVariableClassCompiled(variableCode, payrollCalculationData)
{
    /// <summary>
    /// Instancia fisicamente e isoladamente a classe especialista correspondente ao código mapeado.
    /// </summary>
    /// <returns>Uma nova instância que atende ao contrato de <see cref="IVariableClassCompiled"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Disparada caso o código possua validação sintática positiva, mas falte o mapeamento físico correspondente.</exception>
    public override IVariableClassCompiled CreaterInstanceVariableClassCompiled()
    {
        IVariableClassCompiled variableClassCompiled;

        switch (_variableCode)
        {
            // Stub temporário de desenvolvimento: Utiliza a infraestrutura das classes de variáveis corporativas para validação 
            // estrutural do pipeline de dados.   
             case EPayrollVariableCode.VarBaseSalary:
                 variableClassCompiled = new VarBaseSalary(_variableCode.ToString(), _payrollCalculationData);                
                 break;            
             case EPayrollVariableCode.VarCurrentSalary:
                 variableClassCompiled = new VarCurrentSalary(_variableCode.ToString(), _payrollCalculationData);                
                 break;
            case EPayrollVariableCode.VarContractualHours:
                variableClassCompiled = new VarContractualHours(_variableCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollVariableCode.VarReportedReference:
                variableClassCompiled = new VarReportedReference(_variableCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollVariableCode.VarReportedValue:
                variableClassCompiled = new VarReportedValue(_variableCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollVariableCode.VarStandardDaysInMonth:
                variableClassCompiled = new VarStandardDaysInMonth(_variableCode.ToString(), _payrollCalculationData);                
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_variableCode), _variableCode, "Unsupported payroll variable code.");
        }

        return variableClassCompiled;
    }

    /// <summary>
    /// Define de forma declarativa o escopo e o catálogo de códigos de variáveis que possuem suporte a classes compiladas ativas na PoC.
    /// </summary>
    /// <param name="variableCode">Código sob análise léxica.</param>
    /// <returns><c>true</c> se a variável pertencer ao catálogo regulamentar; caso contrário, <c>false</c>.</returns>   
    private static readonly HashSet<EPayrollVariableCode> _supportedVariables =
    [
        EPayrollVariableCode.VarBaseSalary,
        EPayrollVariableCode.VarCurrentSalary,
        EPayrollVariableCode.VarContractualHours,
        EPayrollVariableCode.VarReportedReference,
        EPayrollVariableCode.VarReportedValue,
        EPayrollVariableCode.VarStandardDaysInMonth
    ];

    public override bool IsValidVariableClassCompiled(EPayrollVariableCode variableCode)
        => _supportedVariables.Contains(variableCode);
}
