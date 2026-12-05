namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables;

/// <summary>
/// Executa a regra de cálculo do Salário Base discriminando o comportamento 
/// contratual de funcionários mensalistas e horistas.
/// </summary>
/// <returns>Um <see cref="ReturnVariableCalculatorDto"/> com o resultado final do processamento.</returns>
public class VarBaseSalary(string variableCode, PayrollCalculationDataDto payrollCalculationData)
    : VariableClassCompiled(variableCode, payrollCalculationData), IVariableClassCompiled
{
    private decimal VariableClassValue { get; set; }

    public override ReturnVariableCalculatorDto Calculate()
    {
        switch (_employee.SalaryType)
        {
            case ESalaryType.Monthly:
                // Cenário 1: Funcionário Mensalista (Usa o DTO de retorno herdado da base)
                MonthlyCalculate();
                break;
            case ESalaryType.Hourly:
                // Cenário 2: Funcionário Horista
                HourlyCalculate();
                break;
            default:
                ResetPropertiesValue();
                break;
        }

        SetValue(VariableClassValue);
        
        return VariableCalculatorResult; 
    }

    /// <summary>
    /// Executa a rotina de apuração do Salário Base para o perfil de colaborador Mensalista.
    /// Resolve dias comerciais padrão (30) versus dias de calendário civil real sob demanda corporativa.
    /// </summary>
    private void MonthlyCalculate()
    {
        VariableClassValue = _employee.BaseSalary;
    }

    /// <summary>
    /// Executa a rotina de apuração do Salário Base para o perfil Horista, 
    /// utilizando a referência calculada ou informada como multiplicador direto do valor hora.
    /// </summary>
    private void HourlyCalculate()
    {
        VariableClassValue = _employee.BaseSalary * _employee.ContractualHours;    
    }
}
