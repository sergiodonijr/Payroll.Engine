namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents;

/// <summary>
/// Classe especialista e compilada responsável pela apuração e retenção da contribuição previdenciária 
/// oficial (DE015 - Desconto de INSS) aplicada sobre o holerite do colaborador.
/// </summary>
public class DE015Event(string eventCode, PayrollCalculationDataDto payrollCalculationData)
    : EventClassCompiled(eventCode, payrollCalculationData), IEventClassCompiled
{
    /// <summary>
    /// Orquestra o cálculo do INSS respeitando a cadeia de dependência fiscal (IN001 -> DE015) 
    /// e a tabela progressiva vigente na competência.
    /// </summary>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> contendo a alíquota efetiva (Referência) e o valor descontado.</returns> 
    public override ReturnEventCalculatorDto Calculate()
    {
        // NOTA DE ARQUITETURA (Cadeia de Dependência Fiscal): Aciona diretamente o evento acumulador IN001 
        // para garantir que a base de incidência previdenciária esteja apurada antes da aplicação das faixas, 
        // independentemente da ordem em que as rubricas foram lançadas no holerite.            
        var inssTaxBase = new IN001Event(nameof(EPayrollEventCode.IN001), _payrollCalculationData)
            .Calculate()
            .Value;

        // Padrão 'Fast Fail': Evita consultas às tabelas tributárias quando não há base positiva incidente
        if (inssTaxBase <= 0)
        {
            SetReference(0m);
            SetValue(0m);
            SetIsProcessed(true);

            return EventCalculatorResult;
        }
       
        // NOTA DE NEGÓCIO (Tabela Progressiva & Teto): Delega o fatiamento por degraus salariais 
        // ao utilitário fiscal do Domínio, respeitando a vigência histórica da tabela e o teto previdenciário.
        var inssData = UtilsTaxCalculation.InssCalculate(_enterprise.PaymentDate, inssTaxBase);
        
        if (inssData is null)
        {
            ResetPropertiesValue();
            return EventCalculatorResult;
        }

        SetReference(inssData.TaxReference);
        SetValue(inssData.TaxValue);
        SetIsProcessed(true);

        return EventCalculatorResult;
    }
}