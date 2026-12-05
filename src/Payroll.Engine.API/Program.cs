using Payroll.Engine.Application.UseCases;
using Payroll.Engine.Domain.Dtos;
using Payroll.Engine.Infrastructure.Evaluation;
using Payroll.Engine.Infrastructure.Reports;
using static Payroll.Engine.Domain.Utils.DataLoad;

namespace Payroll.EventEngine.API;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("=== STARTING EVENT ENGINE BENCHMARK (PoC) ===");

        // Carrega os dados de entrada (simulados) para o cálculo da folha de pagamento
        PayrollEnterpriseDto enterprise = DefaultDataPayrollEnterpriseDto();
        List<PayrollEmployeeDto> listEmployee = DefaultDataListPayrollEmployeeDto();
        List<EmployeePaySlipDto> listPaySlip = DefaultDataListEmployeePaySlipDto();
        Console.WriteLine("=== INPUT DATA LOADED SUCCESSFULLY ===");

        // Instancia o motor (Infrastructure) e injeta no Caso de Uso (Application)
        var payrollCalculator = new PayrollCalculator(enterprise, listEmployee, listPaySlip);        
        var calculatePayrollUseCase = new CalculatePayrollUseCase(payrollCalculator);
        
        // Executa o Caso de Uso para calcular a folha de pagamento
        var listPaySlipCalculated = calculatePayrollUseCase.Execute();        
        
        Console.WriteLine("=== PAYROLL CALCULATOR INSTANTIATED SUCCESSFULLY ===");

        // Exibe o relatório consolidado no console
        var reportPaySlip = new ReportPaySlip(enterprise, listPaySlipCalculated);
        reportPaySlip.PrintResults();

        Console.WriteLine("=== PIPELINE EXECUTED SUCCESSFULLY ===");        
        Console.WriteLine();
    }
}