namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Classe especialista compilada responsável por apurar o salário vigente do colaborador na competência.
/// NOTA DE ARQUITETURA: Demonstra a composição entre variáveis compiladas (delegando inicialmente 
/// para <see cref="VarBaseSalary"/>), mantendo ciclo de vida independente para futuras regras de 
/// evolução salarial, médias variáveis ou proporcionalidade na competência.
/// </summary>
public class VarCurrentSalary(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
    /// <summary>
    /// Computa o salário vigente consolidado para o colaborador no contexto atual da folha.
    /// </summary>    
    public override ReturnVariableCalculatorDto Calculate()
    {
        var valueBaseSalary = new VarBaseSalary(nameof(EPayrollVariableCode.VarBaseSalary), _payrollCalculationData)
            .Calculate()
            .Value;

        SetValue(valueBaseSalary);

        return VariableCalculatorResult; 
    }
}
