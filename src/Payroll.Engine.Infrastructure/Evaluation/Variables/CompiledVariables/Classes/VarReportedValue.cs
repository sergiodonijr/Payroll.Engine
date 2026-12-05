namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Classe especialista compilada responsável por recuperar o valor monetário informado manualmente no lançamento da rubrica atual do holerite (Ex: valor de horas extras, adicionais, descontos).
/// </summary>
/// <param name="variableCode"></param>
/// <param name="payrollCalculationData"></param>
public class VarReportedValue(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
    public override ReturnVariableCalculatorDto Calculate()
    {
        SetValue(_paySlip.EventValue);
        
        return VariableCalculatorResult;
    }
}
