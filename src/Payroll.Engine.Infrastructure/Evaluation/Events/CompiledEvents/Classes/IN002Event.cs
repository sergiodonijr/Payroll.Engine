namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents;

/// <summary>
/// Classe especialista e compilada responsável por apurar e registrar no holerite 
/// a Base de Cálculo da Previdência Social (IN002 - Incidência de IRRF).
/// </summary>
public class IN002Event(string eventCode, PayrollCalculationDataDto payrollCalculationData)
    : EventClassCompiled(eventCode, payrollCalculationData), IEventClassCompiled
{
    /// <summary>
    /// Executa a apuração da base acumuladora delegando o processamento ao motor auxiliar de incidências.
    /// </summary>    
    public override ReturnEventCalculatorDto Calculate()
    {
        // NOTA DE ARQUITETURA: Converte a string de entrada para chave forte (EPayrollEventCode) via método 
        // centralizado do Domínio, eliminando strings mágicas e garantindo segurança em tempo de compilação.
        var eventEnum = PayrollEvent.ParseEventCode(_eventCode);

        // NOTA DE DESIGN (Facade Pattern): Aciona o motor especialista de incidências através de sua fachada estática, 
        // mantendo a classe de evento enxuta e desacoplada da mecânica interna de filtragem tributária.      
        var eventBaseValue = EventIncidenceCalculation.GetValueEventIncidenceCalculation(eventEnum, _payrollCalculationData);
        
        SetValue(eventBaseValue);
        SetIsProcessed(true);
        
        return EventCalculatorResult;
    }
}
