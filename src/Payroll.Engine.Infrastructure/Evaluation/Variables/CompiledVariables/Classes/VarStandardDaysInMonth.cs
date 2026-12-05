namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Classe especialista compilada responsável por recuperar a quantidade de dias padrão do mês vigente, conforme definido pelo catálogo de regras corporativas.
/// </summary>
/// <param name="variableCode"></param>
/// <param name="payrollCalculationData"></param>
public class VarStandardDaysInMonth(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
    public override ReturnVariableCalculatorDto Calculate()
    {
        SetValue(ConstantsPayroll.StandardDaysInMonth);
        
        return VariableCalculatorResult;
    }
}
