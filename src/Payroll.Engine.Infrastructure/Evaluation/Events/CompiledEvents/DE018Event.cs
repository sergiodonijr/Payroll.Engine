namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents;

/// <summary>
/// Classe especialista e compilada responsável pela apuração e retenção do Imposto de Renda Retido na Fonte 
/// (DE018 - Desconto de IRRF) aplicada sobre o holerite do colaborador.
/// </summary>
public class DE018Event(string eventCode, PayrollCalculationDataDto payrollCalculationData)
    : EventClassCompiled(eventCode, payrollCalculationData), IEventClassCompiled
{
    /// <summary>
    /// Orquestra o cálculo do IRRF respeitando a cadeia de dependência fiscal (IN002 - DE015 -> DE018) 
    /// e o Regime de Caixa (data de pagamento) para localização da tabela progressiva vigente.
    /// </summary>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> contendo a alíquota efetiva (Referência) e o imposto retido.</returns>
    public override ReturnEventCalculatorDto Calculate()
    {
        // NOTA DE ARQUITETURA (Cadeia de Dependência Fiscal - Passo 1): Apura o montante bruto de 
        // rendimentos tributáveis incidentes para IRRF através do evento acumulador IN002.  
        var irrfTaxableBase = new IN002Event(nameof(EPayrollEventCode.IN002), _payrollCalculationData)
            .Calculate()
            .Value;            

        // Padrão 'Fast Fail': Aborta o processamento caso não existam rendimentos tributáveis positivos
        if (irrfTaxableBase <= 0)
        {
            SetReference(0m);
            SetValue(0m);
            SetIsProcessed(true);

            return EventCalculatorResult;
        }

        // NOTA DE ARQUITETURA (Cadeia de Dependência Fiscal - Passo 2): Resolve o desconto oficial 
        // da Previdência Social (DE015) para aplicá-lo como dedução legal obrigatória da base do IRRF.   
        var inssDeduction = new DE015Event(nameof(EPayrollEventCode.DE015), _payrollCalculationData)
            .Calculate()
            .Value;

        // NOTA DE NEGÓCIO (Base Líquida & Regime de Caixa): Subtrai a dedução previdenciária da base bruta 
        // e submete o líquido tributável à tabela vigente na data de pagamento (_enterprise.PaymentDate).  
        var baseValue = irrfTaxableBase - inssDeduction;          
        var irrfData = UtilsTaxCalculation.IrrfCalculate(_enterprise.PaymentDate, baseValue);
        
        if (irrfData is null)
        {
            ResetPropertiesValue();
            return EventCalculatorResult;
        }

        SetReference(irrfData.TaxReference);
        SetValue(irrfData.TaxValue);
        SetIsProcessed(true);

        return EventCalculatorResult;
    }
}
