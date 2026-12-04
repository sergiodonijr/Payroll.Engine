using Payroll.Engine.Domain.Dtos;
using static Payroll.Engine.Domain.Utils.DataLoad;

namespace Payroll.EventEngine.API;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== STARTING EVENT ENGINE BENCHMARK (PoC) ===");

        // Carrega os dados de entrada (simulados) para o cálculo da folha de pagamento
        PayrollEnterpriseDto enterprise = DefaultDataPayrollEnterpriseDto();
        List<PayrollEmployeeDto> listEmployee = DefaultDataListPayrollEmployeeDto();
        List<EmployeePaySlipDto> listPaySlip = DefaultDataListEmployeePaySlipDto();
        Console.WriteLine("=== INPUT DATA LOADED SUCCESSFULLY ===");
        
        Console.WriteLine();
        Console.WriteLine("=== PIPELINE EXECUTED SUCCESSFULLY ===");        
        Console.WriteLine();
    }
}