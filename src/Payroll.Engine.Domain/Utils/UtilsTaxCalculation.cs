namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Motor utilitário puro e estático responsável pela execução matemática das tabelas tributárias 
/// progressivas oficiais (INSS e IRRF).
/// NOTA DE ARQUITETURA: Isolado no Domínio como função pura (sem estado ou dependências de infraestrutura), 
/// garantindo determinismo absoluto em testes unitários e auditorias contábeis.
/// </summary>
public static class UtilsTaxCalculation
{
    /// <summary>
    /// Calcula a contribuição previdenciária oficial (INSS) aplicando o fatiamento progressivo 
    /// por degraus salariais até o teto máximo vigente na competência.
    /// </summary>
    /// <param name="baseDate">Data de referência para consulta da vigência histórica da tabela.</param>
    /// <param name="baseValue">Base de cálculo apurada (proventos tributáveis menos descontos incidentes).</param>
    /// <returns>Um <see cref="ReturnTaxCalculationDto"/> contendo a alíquota da faixa final e o valor retido arredondado.</returns>
    public static ReturnTaxCalculationDto InssCalculate(DateTime baseDate, decimal baseValue)
    {
        var returnTaxCalculation = new ReturnTaxCalculationDto();

        // Padrão 'Fast Fail': Evita consultas às tabelas quando não há base positiva tributável
        if (baseValue <= 0)
        {
            return returnTaxCalculation;            
        }

        var inssData = MockListINSS.GetDataINSS(baseDate);
        if (inssData?.ListInssTaxRange is null || inssData.ListInssTaxRange.Count == 0)
        {
            return returnTaxCalculation;            
        }

        // NOTA DE NEGÓCIO (Trava de Teto Previdenciário): Se a base ultrapassar o limite máximo da tabela, 
        // limita a base efetiva ao teto para que o fatiamento progressivo some todas as faixas até o limite legal.
        var inssMaxRange = inssData.ListInssTaxRange.MaxBy(x => x.FinishValue);
        decimal effectiveBase = inssMaxRange is not null && baseValue > inssMaxRange.FinishValue
            ? inssMaxRange.FinishValue
            : baseValue;

        decimal taxReference = 0m;
        decimal taxValue = 0m;
        decimal previousLimitRange = 0m;

        foreach (var item in inssData.ListInssTaxRange.OrderBy(o => o.StartValue))
        {
            if (effectiveBase > previousLimitRange)
            {
                // Isola estritamente a parcela salarial contida dentro do degrau atual
                decimal rangeValue = Math.Min(effectiveBase, item.FinishValue) - previousLimitRange;
                taxValue += rangeValue * item.Tax;
                taxReference = item.Tax;

                // Interrompe o fatiamento assim que a base efetiva estiver contida na faixa atual
                if (effectiveBase <= item.FinishValue)
                {
                    break;
                }

                previousLimitRange = item.FinishValue;
            }
        }

        // Converte a alíquota para escala percentual visual (Ex: 0.14 -> 14.00) e aplica arredondamento contábil estrito
        returnTaxCalculation.TaxReference = taxReference * 100m; 
        returnTaxCalculation.TaxValue = Math.Round(taxValue, 2, MidpointRounding.AwayFromZero);

        return returnTaxCalculation;
    }

    /// <summary>
    /// Calcula o Imposto de Renda Retido na Fonte (IRRF) enquadrando a base líquida tributável 
    /// na faixa correspondente e subtraindo a parcela a deduzir oficial vigente na data de pagamento.
    /// </summary>
    /// <param name="baseDate">Data de pagamento (Regime de Caixa) para localização da tabela vigente.</param>
    /// <param name="baseValue">Base líquida tributável (Rendimentos tributáveis menos deduções legais como INSS).</param>
    /// <returns>Um <see cref="ReturnTaxCalculationDto"/> contendo a alíquota efetiva, o imposto retido e a dedução aplicada.</returns>
    public static ReturnTaxCalculationDto IrrfCalculate(DateTime baseDate, decimal baseValue)
    {
        var returnTaxCalculation = new ReturnTaxCalculationDto();

        // Padrão 'Fast Fail': Evita processamento desnecessário para bases nulas ou negativas
        if (baseValue <= 0)
        {
            return returnTaxCalculation;            
        }

        var irrfData = MockListIRRF.GetDataIRRF(baseDate);
        if (irrfData?.ListIrrfTaxRange is null || irrfData.ListIrrfTaxRange.Count == 0)
        {
            return returnTaxCalculation;            
        }

        foreach (var item in irrfData.ListIrrfTaxRange.OrderBy(o => o.StartValue))
        {
            if (baseValue <= item.FinishValue)
            {
                returnTaxCalculation.TaxReference = item.Tax * 100m; 
                returnTaxCalculation.TaxValue = Math.Round(Math.Max(0m, (baseValue * item.Tax) - item.Deduction), 2, MidpointRounding.AwayFromZero);
                returnTaxCalculation.TaxDeduction = item.Deduction;

                return returnTaxCalculation;
            }
        }

        return returnTaxCalculation;
    }
}
