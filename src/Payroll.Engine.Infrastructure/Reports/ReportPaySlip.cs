using System.Text;
using Payroll.Engine.Infrastructure.Reports.interfaces;

namespace Payroll.Engine.Infrastructure.Reports;

/// <summary>
/// Classe responsável por gerar e imprimir relatórios de folha de pagamento, especificamente contracheques.
/// </summary>
/// <param name="enterprise"></param>
/// <param name="listPaySlip"></param>
public class ReportPaySlip(
    PayrollEnterpriseDto enterprise,
    List<EmployeePaySlipDto> listPaySlip) 
        : IReportPaySlip
{
    private readonly PayrollEnterpriseDto _enterprise = enterprise ?? throw new ArgumentNullException(nameof(enterprise));
    private readonly List<EmployeePaySlipDto> _listPaySlip = listPaySlip ?? throw new ArgumentNullException(nameof(listPaySlip)); 
    private List<EmployeePaySlipDto> _listOrderedPaySlips = [];
    private List<EmployeePaySlipDto> _listMainEventsPaySlip = [];
    private List<EmployeePaySlipDto> _listIncidenceBaseEventsPaySlip = [];
    private List<EmployeePaySlipDto> _listNoPrecessedEventsPaySlip = [];
    private readonly int MaxWidthScreen = 100;
    const int MaxWidthColumnPaySlipEventCode = 8;
    const int MaxWidthColumnPaySlipEventDescription = 35;
    const int MaxWidthColumnPaySlipEventReference = 10;
    const int MaxWidthColumnPaySlipEventValue = 10;
    const int MaxWidthColumnPaySlipFooterIncidenceBaseEvent = 10;
    const int MaxWidthColumnPaySlipFooterEarningDeduction = 13;
    const int MaxWidthColumnPaySlipFooterNetSalary = 14;
    const int MaxWidthColumnPaySlipOccurenceEnterprise = 10;
    const int MaxWidthColumnPaySlipOccurenceEmployee = 10;
    const int MaxWidthColumnPaySlipOccurenceMessage = 23;

    public void PrintResults()
    {        
        LoadData();
        PrintData();
    }

    private void LoadData()
    {
        // Ordenação multicritério explícita e tipada para evitar reflexão ou quebras de IComparable
       _listOrderedPaySlips = [.. _listPaySlip
            .OrderBy(o => o.EnterpriseId)
            .ThenBy(o => o.EmployeeId)
            .ThenBy(o => o.EventType)
            .ThenBy(o => o.EventCode)];
        
        _listMainEventsPaySlip = LoadListOrderedPaySlips(x => x.IsProcessed && !x.IsIncidenceBase);
        _listIncidenceBaseEventsPaySlip = LoadListOrderedPaySlips(x => x.IsProcessed && x.IsIncidenceBase);
        _listNoPrecessedEventsPaySlip = LoadListOrderedPaySlips(x => !x.IsProcessed);
    }

    private List<EmployeePaySlipDto> LoadListOrderedPaySlips(Func<EmployeePaySlipDto, bool> condition)
        => [.. _listOrderedPaySlips.Where(condition)];

    private void PrintHeadReport()
    {
        PrintLineDelimeter();
        PrintCentered("REPORT PAYROLL ENGINE");

        StringBuilder sb = new();
            sb.Append($"| {"Generation Mode: " + enterprise.PayrollGenerationMode.ToString(), -48} ");
            sb.Append($" {"Payment Date: " + enterprise.PaymentDate.ToString("dd/MM/yyyy"), -48} |");

        Console.WriteLine(sb);
    }  
       
    private void PrintData()
    {
        if (enterprise is null)
        {
            PrintCentered("No Report data!");
            PrintLineDelimeter();
            return;
        }

        PrintHeadReport();

        var listEnterpriseGroup = _listOrderedPaySlips
            .GroupBy(x => new
            {
                x.EnterpriseId,
            })
            .Select(g => g.Key)
            .ToList();

        foreach (var item in listEnterpriseGroup)
        {
            PrintHeaderEnterprise(item.EnterpriseId);
            PrintPaySlipData(item.EnterpriseId);
        }

        PrintNoProcessedEventsPaySlip();
    }

    private void PrintPaySlipData(int enterpriseId)
    {
        var listEmployeeGroup = _listOrderedPaySlips
            .GroupBy(x => new
            {
                x.EnterpriseId,
                x.EmployeeId
            })
            .Select(g => g.Key)
            .Where(w => w.EnterpriseId == enterpriseId)
            .ToList();

        foreach (var item in listEmployeeGroup)
        {
            PrintHeaderEmployee(item.EmployeeId);
            PrintPaySlipEmployeeData(item.EnterpriseId, item.EmployeeId);
        }

        PrintLineDelimeter();
    }

    private void PrintPaySlipEmployeeData(int enterpriseId, int employeeId)
    {
        var listPaySlipEmployeeMainEvents = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId)
            .ToList();

        if (listPaySlipEmployeeMainEvents is null || listPaySlipEmployeeMainEvents.Count == 0)
        {
            return;
        }

        PrintHeadPaySlipEmployeeMainEvents();

        foreach (var item in listPaySlipEmployeeMainEvents)
        {
            PrintContentPaySlipEmployeeMainEvents(item);
        }

        PrintPaySlipEmployeeFooterIncidenceBaseEvent(enterpriseId, employeeId);
        PrintPaySlipEmployeeFooterNetSalary(enterpriseId, employeeId);
    }

    private void PrintNoProcessedEventsPaySlip()
    {
        if (_listNoPrecessedEventsPaySlip.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine();

        PrintLineDelimeter();
        PrintCentered("Occurrences ");
        PrintHeadPaySlipEmployeeOccurrences();

        foreach(var item in _listNoPrecessedEventsPaySlip)
        {
            PrintPaySlipEmployeeOccurrences(item);
        }

        PrintLineDelimeter();
    }    

    private void PrintLineDelimeter()
        => Console.WriteLine($"|{string.Empty.PadLeft(MaxWidthScreen, '-')}|");

    private void PrintCentered(string text)
    {
        int internalWidth = MaxWidthScreen -2;

        string textAdjusted = text.Length > internalWidth
            ? text[..internalWidth]
            : text;

        string textCentered = textAdjusted
            .PadLeft((internalWidth + textAdjusted.Length) / 2)
            .PadRight(internalWidth);

        Console.WriteLine($"| {textCentered} |");
    }

    private static string SimpleCentered(string text, int internalWidth)
    {
        string textAdjusted = text.Length > internalWidth
            ? text[..internalWidth]
            : text;

        string textCentered = textAdjusted
            .PadLeft((internalWidth + textAdjusted.Length) / 2)
            .PadRight(internalWidth);

        return textCentered;
    }             

    private void PrintHeaderEnterprise(int enterpriseId)
    {
        PrintLineDelimeter();
        string title = $"Performing calculations for the company (No. {enterpriseId})";
        PrintCentered(title);
    }

    private void PrintHeaderEmployee(int employeeId)
    {
        PrintLineDelimeter();
        string title = $"Performing calculation for Employee (No. {employeeId})";
        PrintCentered(title);
    }

    private void PrintHeadPaySlipEmployeeMainEvents()
    {
        PrintLineDelimeter();

        StringBuilder sb = new();
            sb.Append($"| {"", -46} ");
            sb.Append($"|{SimpleCentered("Earning",25)}|");
            sb.AppendLine($"{SimpleCentered("Deduction",25)}|");
            
            sb.Append($"| {"Event", -MaxWidthColumnPaySlipEventCode} ");
            sb.Append($"| {"Description", -MaxWidthColumnPaySlipEventDescription} ");
            sb.Append($"| {"Reference", -MaxWidthColumnPaySlipEventReference} ");
            sb.Append($"| {"Value", -MaxWidthColumnPaySlipEventValue} ");
            sb.Append($"| {"Reference", -MaxWidthColumnPaySlipEventReference} ");
            sb.Append($"| {"Value", -MaxWidthColumnPaySlipEventValue} |");

        Console.WriteLine(sb);

        PrintLineDelimeter();
    }  

    private void PrintHeadPaySlipEmployeeFooter()
    {
        PrintLineDelimeter();

        StringBuilder sb = new();
            sb.Append($"| {"Base INSS", MaxWidthColumnPaySlipFooterIncidenceBaseEvent} ");
            sb.Append($"| {"Base IRRF", MaxWidthColumnPaySlipFooterIncidenceBaseEvent} ");
            sb.Append($"| {"Base FGTS", MaxWidthColumnPaySlipFooterIncidenceBaseEvent} ");
            sb.Append($"| {"Fund FGTS", MaxWidthColumnPaySlipFooterIncidenceBaseEvent} ");
            sb.Append($"| {"Earning", MaxWidthColumnPaySlipFooterEarningDeduction} ");
            sb.Append($"| {"Deduction", MaxWidthColumnPaySlipFooterEarningDeduction} ");
            sb.Append($"| {"Net Salary", MaxWidthColumnPaySlipFooterNetSalary} |");

        Console.WriteLine(sb);
    }      

    private static void PrintContentPaySlipEmployeeMainEvents(EmployeePaySlipDto data)
    {
        var eventReference = string.Empty;
        var eventValue = string.Empty;
        var deductionReference = string.Empty;
        var deductionValue = string.Empty;

        if (data.EventType == EEventType.Deduction)
        {
            deductionReference = string.Format("{0:N2}", data.EventReference);
            deductionValue = string.Format("{0:N2}", data.EventValue);
        }
        else
        {
            eventReference = string.Format("{0:N2}", data.EventReference);
            eventValue = string.Format("{0:N2}", data.EventValue);
        }
            
        StringBuilder sb = new();
            sb.Append($"| {data.EventCode, -MaxWidthColumnPaySlipEventCode} ");
            sb.Append($"| {data.EventDescription, -MaxWidthColumnPaySlipEventDescription} ");
            sb.Append($"| {eventReference.PadLeft(MaxWidthColumnPaySlipEventReference, ' ')} ");
            sb.Append($"| {eventValue.PadLeft(MaxWidthColumnPaySlipEventValue, ' ')} ");
            sb.Append($"| {deductionReference.PadLeft(MaxWidthColumnPaySlipEventReference, ' ')} ");
            sb.Append($"| {deductionValue.PadLeft(MaxWidthColumnPaySlipEventValue, ' ')} |");

        Console.WriteLine(sb);
    }   

    private void PrintPaySlipEmployeeFooterIncidenceBaseEvent(int enterpriseId, int employeeId)
    {
        PrintHeadPaySlipEmployeeFooter();

        var eventCodeIN0001 = 0m; 
        var eventCodeIN0002 = 0m;
        var eventCodeIN0003 = 0m;

        var listIncidenceBaseEventsPaySlip = _listIncidenceBaseEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId)
            .ToList();            

        if (listIncidenceBaseEventsPaySlip is not null)
        {
            foreach (var item in listIncidenceBaseEventsPaySlip)
            {
                var _ = PayrollEvent.ParseEventCode(item.EventCode) switch
                {
                    EPayrollEventCode.IN001 => eventCodeIN0001 = item.EventValue,
                    EPayrollEventCode.IN002 => eventCodeIN0002 = item.EventValue,
                    EPayrollEventCode.IN003 => eventCodeIN0003 = item.EventValue,
                    _ => 0m
                };
            }

            var formatedEventCodeIN0001 = string.Format("{0:N2}", eventCodeIN0001);
            var formatedEventCodeIN0002 = string.Format("{0:N2}", eventCodeIN0002);
            var formatedEventCodeIN0003 = string.Format("{0:N2}", eventCodeIN0003);
            var formatedFgtsDepositRate = string.Format("{0:N2}", eventCodeIN0003 * _enterprise.FgtsDepositRate);


            StringBuilder sb = new();
                sb.Append($"| {formatedEventCodeIN0001.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
                sb.Append($"| {formatedEventCodeIN0002.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
                sb.Append($"| {formatedEventCodeIN0003.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
                sb.Append($"| {formatedFgtsDepositRate.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");

            Console.Write(sb);
        }
    }    

    private void PrintPaySlipEmployeeFooterNetSalary(int enterpriseId, int employeeId)
    {
        var totalEarningValue = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId &&
                        w.EventCode == w.EventCode &&
                        w.EventType == EEventType.Earning)
            .Sum(s => s.EventValue);

        var totalDeductionValue = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId &&
                        w.EventCode == w.EventCode &&
                        w.EventType == EEventType.Deduction)
            .Sum(s => s.EventValue);

        var netSalaryValue = totalEarningValue - totalDeductionValue;     

            var formatedTotalEarningValue = string.Format("{0:N2}", totalEarningValue);
            var formatedTotalDeductionValue = string.Format("{0:N2}", totalDeductionValue);
            var formatedNetSalaryValue = string.Format("{0:N2}", netSalaryValue);


            StringBuilder sb = new();
                sb.Append($"| {formatedTotalEarningValue.PadLeft(MaxWidthColumnPaySlipFooterEarningDeduction, ' ')} ");
                sb.Append($"| {formatedTotalDeductionValue.PadLeft(MaxWidthColumnPaySlipFooterEarningDeduction, ' ')} ");
                sb.Append($"| {formatedNetSalaryValue.PadLeft(MaxWidthColumnPaySlipFooterNetSalary, ' ')} |");

            Console.WriteLine(sb);        
    }

    private void PrintHeadPaySlipEmployeeOccurrences()
    {
        PrintLineDelimeter();

        StringBuilder sb = new();
            sb.Append($"| {"Enterprise", -MaxWidthColumnPaySlipOccurenceEnterprise} ");
            sb.Append($"| {"Employee", -MaxWidthColumnPaySlipOccurenceEmployee} ");
            sb.Append($"| {"Event", -MaxWidthColumnPaySlipEventCode} ");
            sb.Append($"| {"Description", -MaxWidthColumnPaySlipEventDescription} ");
            sb.Append($"| {"Message", -MaxWidthColumnPaySlipOccurenceMessage} |");
            
        Console.WriteLine(sb);

        PrintLineDelimeter();
    }             

    private static void PrintPaySlipEmployeeOccurrences(EmployeePaySlipDto data)
    {
        StringBuilder sb = new();
            sb.Append($"| {data.EnterpriseId, -MaxWidthColumnPaySlipOccurenceEnterprise} ");
            sb.Append($"| {data.EmployeeId, -MaxWidthColumnPaySlipOccurenceEmployee} ");
            sb.Append($"| {data.EventCode, -MaxWidthColumnPaySlipEventCode} ");
            sb.Append($"| {data.EventDescription, -MaxWidthColumnPaySlipEventDescription} ");
            sb.Append($"| {"No processed", -MaxWidthColumnPaySlipOccurenceMessage} |");

        Console.WriteLine(sb);
    }
}
