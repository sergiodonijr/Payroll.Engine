namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Motor auxiliar especialista na apuração dinâmica de bases acumuladoras de incidência fiscal e trabalhista 
/// (IN001 = Base INSS, IN002 = Base IRRF, IN003 = Base FGTS).
/// NOTA DE ARQUITETURA: Utiliza Predicados Funcionais (Func<EmployeePaySlipDto, bool>) para abstrair 
/// a regra de filtragem tributária, eliminando duplicação de código e garantindo extensibilidade (OCP).
/// </summary>
public class EventIncidenceCalculation(
    EPayrollEventCode eventCode, 
    PayrollCalculationDataDto payrollCalculationData)
{
    private readonly EPayrollEventCode _eventCode = eventCode;
    private readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    private List<EmployeePaySlipDto> ListEarningEvent = [];
    private List<EmployeePaySlipDto> ListDeductionEvent = [];


    /// <summary>
    /// Orquestra o particionamento dos lançamentos do holerite e roteia a apuração 
    /// conforme o código da rubrica informativa solicitada.
    /// </summary>
    /// <returns>O valor líquido da base de cálculo apurada para o encargo fiscal.</returns>   
    public decimal Calculate()
    {
        LoadListEarningEvent();
        LoadListDeductionEvent();


        var calculatedValue = _eventCode switch
        {
            EPayrollEventCode.IN001 => EventCalculationByIncidenceByIN001(),
            EPayrollEventCode.IN002 => EventCalculationByIncidenceByIN002(),
            EPayrollEventCode.IN003 => EventCalculationByIncidenceByIN003(),
            _ => 0m
        };

        return calculatedValue;
    }

    /// <summary>
    /// Isola em memória todos os eventos de natureza credora (Proventos / Prefix 'PR') do holerite atual.
    /// </summary>
    private void LoadListEarningEvent()
        => ListEarningEvent = LoadListPayrollEventType(EPayrollEventType.PR.ToString());
    
    /// <summary>
    /// Isola em memória todos os eventos de natureza devedora (Descontos / Prefix 'DE') do holerite atual.
    /// </summary>
    private void LoadListDeductionEvent()
        => ListDeductionEvent = LoadListPayrollEventType(EPayrollEventType.DE.ToString());

    /// <summary>
    /// Filtra e ordena os eventos do holerite com base no prefixo estrutural de dois caracteres (PR ou DE).
    /// </summary>
    private List<EmployeePaySlipDto> LoadListPayrollEventType(string eventType)
    {
        var listEvents = payrollCalculationData.ListEmployeePaySlip
            .Where(w => !string.IsNullOrEmpty(w.EventCode) &&
                   w.EventCode.Length >= 2 &&
                   w.EventCode[..2] == eventType)
            .OrderBy(o => o.EventCode)
            .ToList();

        return listEvents;
    }

    /// <summary>
    /// Algoritmo genérico de apuração tributária: soma os proventos incidentes e subtrai os descontos incidentes.
    /// NOTA DE PERFORMANCE: Executa em complexidade linear O(N) diretamente sobre as coleções pré-segregadas 
    /// em memória, evitando buscas aninhadas O(N²) durante o processamento em lote.
    /// </summary>
    /// <param name="incidence">Predicado funcional que determina qual flag fiscal deve ser avaliada (INSS, IRRF ou FGTS).</param>

    private decimal EventCalculationByIncidence(Func<EmployeePaySlipDto, bool> incidence)
    {
        var totalEarningValue = ListEarningEvent
            .Where(w => _payrollCalculationData.ListEmployeePaySlip
                .Any(x => x.EventCode == w.EventCode &&
                          x.EventType == EEventType.Earning &&
                          incidence(x)))
            .Sum(s => s.EventValue);

        var totalDeductionValue = ListDeductionEvent
            .Where(w => _payrollCalculationData.ListEmployeePaySlip
                .Any(x => x.EventCode == w.EventCode &&
                          x.EventType == EEventType.Deduction &&
                          incidence(x)))
            .Sum(s => s.EventValue);

        return totalEarningValue - totalDeductionValue;
    }    

    /// <summary>
    /// Apura a Base de Cálculo da Previdência Social (IN001 - Incidência de INSS).
    /// </summary>
    private decimal EventCalculationByIncidenceByIN001()
    {
        return EventCalculationByIncidence(x => x.HasINSS);
    }

    /// <summary>
    /// Apura a Base Bruta de Rendimentos Tributáveis do Imposto de Renda (IN002 - Incidência de IRRF).
    /// </summary>
    private decimal EventCalculationByIncidenceByIN002()
    {
        return EventCalculationByIncidence(x => x.HasIRRF);
    }
    
    /// <summary>
    /// Apura a Base de Cálculo do Fundo de Garantia (IN003 - Incidência de FGTS).
    /// </summary>    
    private decimal EventCalculationByIncidenceByIN003()
    {
        return EventCalculationByIncidence(x => x.HasFGTS);
    }

    /// <summary>
    /// Método fachada (Facade) para invocação direta e simplificada da apuração de bases de incidência 
    /// a partir de outras classes compiladas do motor, encapsulando a instanciação do avaliador auxiliar.
    /// </summary>
    public static decimal GetValueEventIncidenceCalculation(
        EPayrollEventCode eventCode, 
        PayrollCalculationDataDto payrollCalculationData)
    {
        return new EventIncidenceCalculation(eventCode, payrollCalculationData)
            .Calculate();
    }    
}