namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Classe especialista compilada responsável por extrair a carga horária mensal contratual 
/// do colaborador ativo (Ex: 220h, 180h, 150h) para uso como divisor em fórmulas de horas extras e adicionais.
/// </summary>
public class VarContractualHours(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
     /// <summary>
    /// Recupera diretamente a jornada mensal contratada registrada no cadastro do colaborador.
    /// </summary>
    /// <returns>Um <see cref="ReturnVariableCalculatorDto"/> contendo a quantidade de horas contratuais.</returns>
    public override ReturnVariableCalculatorDto Calculate()
    {
        SetValue(_employee.ContractualHours);
        
        return VariableCalculatorResult; 
    }
}
