namespace Payroll.EventEngine.Infrastructure.Evaluation;

public class PayrollCalculator(
    PayrollEnterpriseDto enterprise, 
    List<PayrollEmployeeDto> listEmployee, 
    List<EmployeePaySlipDto> listPaySlip) : IPayrollCalculator
{
    private readonly PayrollEnterpriseDto _enterprise = enterprise ?? throw new ArgumentNullException(nameof(enterprise));
    private readonly List<PayrollEmployeeDto> _listEmployee = listEmployee ?? throw new ArgumentNullException(nameof(listEmployee));  
    private readonly List<EmployeePaySlipDto> _listPaySlip = listPaySlip ?? throw new ArgumentNullException(nameof(listPaySlip));

    public List<EmployeePaySlipDto> Calculate()
    {        
        List<EmployeePaySlipDto> calculatedPaySlips = [];
        return calculatedPaySlips;
    }
}
