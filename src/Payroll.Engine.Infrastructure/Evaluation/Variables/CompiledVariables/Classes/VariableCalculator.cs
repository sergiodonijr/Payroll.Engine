namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

/// <summary>
/// Motor de execução especializado para variáveis nativas.
/// Garante a aplicação rígida do ciclo de vida computacional de qualquer classe que assine o contrato compilado.
/// </summary>
/// <param name="variableCode"></param>
/// <param name="paySlip"></param>
/// <param name="payrollCalculationData"></param>
public class VariableCalculator(
    string variableCode,
    EmployeePaySlipDto paySlip,
    PayrollCalculationDataDto payrollCalculationData) : IVariableCalculator
{
    private readonly string _variableCode = variableCode;
    private readonly EmployeePaySlipDto _paySlip = paySlip ?? throw new ArgumentNullException(nameof(paySlip));
    private readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    private readonly PayrollEnterpriseDto _enterprise = payrollCalculationData.Enterprise;
    private readonly PayrollEmployeeDto _employee = payrollCalculationData.Employee;
    private readonly List<EmployeePaySlipDto> _listPaySlipEmployee = payrollCalculationData.ListEmployeePaySlip;
    private PayrollVariable? VariableEnterprise { get; set; }
    private ReturnVariableCalculatorDto ReturnVariableCalculator { get; set; } = new ReturnVariableCalculatorDto();

    public ReturnVariableCalculatorDto Calculate()
    {
        VariableEnterprise = _enterprise.ListPayrollVariable
            .Where(w => w.VariableCode == _variableCode)
            .FirstOrDefault();

        if (VariableEnterprise is null)
        {
            return ReturnVariableCalculator;
        }

        // // Instancia a fachada do ciclo de vida passando o token e o Parameter Object de contexto
        var variableClassCompiled = new VariableClassCompiled(_variableCode, _payrollCalculationData);

        // // Coleta o resultado financeiro imutável resolvidos pela classe filha
         ReturnVariableCalculator = variableClassCompiled.GetVariableCalculatorResult();

        return ReturnVariableCalculator;
    }
}
