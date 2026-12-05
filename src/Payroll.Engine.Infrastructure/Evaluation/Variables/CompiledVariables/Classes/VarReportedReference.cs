namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Classe especialista compilada responsável por recuperar a quantidade ou referência 
/// apontada manualmente no lançamento da rubrica atual do holerite (Ex: horas extras, dias de falta, percentuais).
/// </summary>

public class VarReportedReference(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
    /// <summary>
    /// Lê o valor de referência (<see cref="EmployeePaySlipDto.EventReference"/>) vinculado ao evento em processamento.
    /// </summary>
    /// <returns>Um <see cref="ReturnVariableCalculatorDto"/> contendo a referência informada no holerite.</returns>
      public override ReturnVariableCalculatorDto Calculate()
    {        
        SetValue(_paySlip.EventReference); 
        
        return VariableCalculatorResult; 
    }
}
