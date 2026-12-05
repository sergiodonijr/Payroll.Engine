using System.Text;
using Payroll.Engine.Infrastructure.Reports.interfaces;

namespace Payroll.Engine.Infrastructure.Reports;

/// <summary>
/// Componente de infraestrutura responsável por particionar, consolidar e renderizar
/// o relatório tabular de contracheques (holerites) e ocorrências no console.
/// NOTA DE ARQUITETURA: Atua exclusivamente como camada de apresentação (Read-Only View),
/// consumindo os DTOs já liquidados pelo <see cref="PayrollCalculator"/> sem mutar o estado financeiro.
/// </summary>
/// <param name="enterprise">Metadados corporativos da empresa (modo de geração, data de pagamento e alíquota de FGTS).</param>
/// <param name="listPaySlip">Coleção consolidada de lançamentos processados e não processados dos colaboradores.</param>
public class ReportPaySlip(
    PayrollEnterpriseDto enterprise,
    List<EmployeePaySlipDto> listPaySlip) 
        : IReportPaySlip
{
    private readonly PayrollEnterpriseDto _enterprise = enterprise ?? throw new ArgumentNullException(nameof(enterprise));
    private readonly List<EmployeePaySlipDto> _listPaySlip = listPaySlip ?? throw new ArgumentNullException(nameof(listPaySlip)); 

    // Particionamento em memória por responsabilidade contábil
    private List<EmployeePaySlipDto> _listOrderedPaySlips = [];
    private List<EmployeePaySlipDto> _listMainEventsPaySlip = [];
    private List<EmployeePaySlipDto> _listIncidenceBaseEventsPaySlip = [];
    private List<EmployeePaySlipDto> _listNoProcessedEventsPaySlip = [];
    
    // Constantes de layout tabular (largura fixa de 100 caracteres para alinhamento determinístico)
    private const int MaxWidthScreen = 100;
    private const int MaxWidthColumnPaySlipEventCode = 8;
    private const int MaxWidthColumnPaySlipEventDescription = 35;
    private const int MaxWidthColumnPaySlipEventReference = 10;
    private const int MaxWidthColumnPaySlipEventValue = 10;
    private const int MaxWidthColumnPaySlipFooterIncidenceBaseEvent = 10;
    private const int MaxWidthColumnPaySlipFooterEarningDeduction = 13;
    private const int MaxWidthColumnPaySlipFooterNetSalary = 14;
    private const int MaxWidthColumnPaySlipOccurenceEnterprise = 10;
    private const int MaxWidthColumnPaySlipOccurenceEmployee = 10;
    private const int MaxWidthColumnPaySlipOccurenceMessage = 23;

    /// <summary>
    /// Ponto de entrada principal que orquestra o particionamento dos dados e a renderização completa no terminal.
    /// </summary>
    public void PrintResults()
    {        
        LoadData();
        PrintData();
    }

    /// <summary>
    /// Ordena os lançamentos por Empresa, Colaborador e Natureza Contábil, segregando-os em três visões:
    /// 1) Rubricas principais do holerite; 2) Bases acumuladoras fiscais (IN001..IN003); 3) Ocorrências não processadas.
    /// </summary>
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
        _listNoProcessedEventsPaySlip = LoadListOrderedPaySlips(x => !x.IsProcessed);
    }

    /// <summary>
    /// Filtra a coleção mestre ordenada aplicando o predicado de particionamento informado.
    /// </summary>
    private List<EmployeePaySlipDto> LoadListOrderedPaySlips(Func<EmployeePaySlipDto, bool> condition)
        => [.. _listOrderedPaySlips.Where(condition)];

    /// <summary>
    /// Renderiza o cabeçalho global do relatório com o modo de geração da folha e a data de pagamento.
    /// </summary>
    private void PrintHeadReport()
    {
        PrintLineDelimeter();
        PrintCentered("REPORT PAYROLL ENGINE");

        StringBuilder sb = new();
        sb.Append($"| {"Generation Mode: " + _enterprise.PayrollGenerationMode, -48} ");
        sb.Append($" {"Payment Date: " + _enterprise.PaymentDate.ToString("dd/MM/yyyy"), -48} |");

        Console.WriteLine(sb);
    }  
           
    /// <summary>
    /// Orquestra a impressão hierárquica agrupada por Empresa, seguida pelo painel consolidado de Ocorrências.
    /// </summary>
    private void PrintData()
    {
        if (_enterprise is null)
        {
            PrintCentered("No Report data!");
            PrintLineDelimeter();
            return;
        }

        PrintHeadReport();

        var listEnterpriseGroup = _listOrderedPaySlips
            .GroupBy(x => new { x.EnterpriseId })
            .Select(g => g.Key)
            .ToList();

        foreach (var item in listEnterpriseGroup)
        {
            PrintHeaderEnterprise(item.EnterpriseId);
            PrintPaySlipData(item.EnterpriseId);
        }

        PrintNoProcessedEventsPaySlip();
    }
        
    /// <summary>
    /// Itera pelos colaboradores vinculados à empresa renderizando seus respectivos contracheques individuais.
    /// </summary>
    private void PrintPaySlipData(int enterpriseId)
    {
        var listEmployeeGroup = _listOrderedPaySlips
            .GroupBy(x => new { x.EnterpriseId, x.EmployeeId })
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
        
    /// <summary>
    /// Renderiza o corpo de rubricas (Proventos, Descontos e Informativos) e o rodapé fiscal/líquido de um colaborador.
    /// </summary>
    private void PrintPaySlipEmployeeData(int enterpriseId, int employeeId)
    {
        var listPaySlipEmployeeMainEvents = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId)
            .ToList();

        if (listPaySlipEmployeeMainEvents.Count == 0)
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
    
    /// <summary>
    /// Renderiza a tabela de auditoria para eventos que não puderam ser processados (<c>IsProcessed == false</c>),
    /// garantindo rastreabilidade operacional sem interromper o cálculo do lote.
    /// </summary>
    private void PrintNoProcessedEventsPaySlip()
    {
        if (_listNoProcessedEventsPaySlip.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine();

        PrintLineDelimeter();
        PrintCentered("Occurrences");
        PrintHeadPaySlipEmployeeOccurrences();

        foreach (var item in _listNoProcessedEventsPaySlip)
        {
            PrintPaySlipEmployeeOccurrences(item);
        }

        PrintLineDelimeter();
    }    

    
    private static void PrintLineDelimeter()
        => Console.WriteLine($"|{string.Empty.PadLeft(MaxWidthScreen, '-')}|");

    private static void PrintCentered(string text)
    {
        int internalWidth = MaxWidthScreen - 2;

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

        return textAdjusted
            .PadLeft((internalWidth + textAdjusted.Length) / 2)
            .PadRight(internalWidth);
    }             

    private static void PrintHeaderEnterprise(int enterpriseId)
    {
        PrintLineDelimeter();
        PrintCentered($"Performing calculations for the company (No. {enterpriseId})");
    }

    private static void PrintHeaderEmployee(int employeeId)
    {
        PrintLineDelimeter();
        PrintCentered($"Performing calculation for Employee (No. {employeeId})");
    }

    private static void PrintHeadPaySlipEmployeeMainEvents()
    {
        PrintLineDelimeter();

        StringBuilder sb = new();
        sb.Append($"| {"", -46} ");
        sb.Append($"|{SimpleCentered("Earning", 25)}|");
        sb.AppendLine($"{SimpleCentered("Deduction", 25)}|");
        
        sb.Append($"| {"Event", -MaxWidthColumnPaySlipEventCode} ");
        sb.Append($"| {"Description", -MaxWidthColumnPaySlipEventDescription} ");
        sb.Append($"| {"Reference", -MaxWidthColumnPaySlipEventReference} ");
        sb.Append($"| {"Value", -MaxWidthColumnPaySlipEventValue} ");
        sb.Append($"| {"Reference", -MaxWidthColumnPaySlipEventReference} ");
        sb.Append($"| {"Value", -MaxWidthColumnPaySlipEventValue} |");

        Console.WriteLine(sb);

        PrintLineDelimeter();
    }  

    private static void PrintHeadPaySlipEmployeeFooter()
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
            
    /// <summary>  
    /// Extrai os valores das bases acumuladoras fiscais (IN001, IN002, IN003) do colaborador
    /// e apura o encargo patronal de FGTS aplicando o arredondamento padrão oficial.
    /// </summary>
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

        foreach (var item in listIncidenceBaseEventsPaySlip)
        {
            _ = PayrollEvent.ParseEventCode(item.EventCode) switch
            {
            EPayrollEventCode.IN001 => eventCodeIN0001 = item.EventValue,
            EPayrollEventCode.IN002 => eventCodeIN0002 = item.EventValue,
            EPayrollEventCode.IN003 => eventCodeIN0003 = item.EventValue,
            _ => 0m
            };
        }

        decimal fgtsDepositValue = HelperPayrollCalculation
            .PayrollRoundValue(eventCodeIN0003 * _enterprise.FgtsDepositRate);

        var formattedEventCodeIN0001 = string.Format("{0:N2}", eventCodeIN0001);
        var formattedEventCodeIN0002 = string.Format("{0:N2}", eventCodeIN0002);
        var formattedEventCodeIN0003 = string.Format("{0:N2}", eventCodeIN0003);
        var formattedFgtsDepositRate = string.Format("{0:N2}", fgtsDepositValue);

        StringBuilder sb = new();
            sb.Append($"| {formattedEventCodeIN0001.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
            sb.Append($"| {formattedEventCodeIN0002.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
            sb.Append($"| {formattedEventCodeIN0003.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
            sb.Append($"| {formattedFgtsDepositRate.PadLeft(MaxWidthColumnPaySlipFooterIncidenceBaseEvent, ' ')} ");
        
        Console.Write(sb);
    }
        
    /// <summary>  
    /// Consolida o somatório de Proventos (Earning), Descontos (Deduction) e Salário Líquido (Net Salary).
    /// NOTA DE NEGÓCIO: Rubricas informativas (IN* e ID*) não compõem os totais financeiros líquidos.
    /// </summary>  
    private void PrintPaySlipEmployeeFooterNetSalary(int enterpriseId, int employeeId)
    {
        var totalEarningValue = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId &&
                        w.EventType == EEventType.Earning)
            .Sum(s => s.EventValue);

        var totalDeductionValue = _listMainEventsPaySlip
            .Where(w => w.EnterpriseId == enterpriseId &&
                        w.EmployeeId == employeeId &&
                        w.EventType == EEventType.Deduction)
            .Sum(s => s.EventValue);
        
        var netSalaryValue = totalEarningValue - totalDeductionValue;
        var formattedTotalEarningValue = string.Format("{0:N2}", totalEarningValue);
        var formattedTotalDeductionValue = string.Format("{0:N2}", totalDeductionValue);
        var formattedNetSalaryValue = string.Format("{0:N2}", netSalaryValue);
        
        StringBuilder sb = new();
            sb.Append($"| {formattedTotalEarningValue.PadLeft(MaxWidthColumnPaySlipFooterEarningDeduction, ' ')} ");
            sb.Append($"| {formattedTotalDeductionValue.PadLeft(MaxWidthColumnPaySlipFooterEarningDeduction, ' ')} ");
            sb.Append($"| {formattedNetSalaryValue.PadLeft(MaxWidthColumnPaySlipFooterNetSalary, ' ')} |");
        
        Console.WriteLine(sb);
    }            

    private static void PrintHeadPaySlipEmployeeOccurrences()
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
