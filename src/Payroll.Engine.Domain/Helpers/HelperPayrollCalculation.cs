namespace Payroll.Engine.Domain.Helpers;

/// <summary>
/// Utilitário centralizado de domínio responsável por garantir invariantes matemáticas
/// e fiscais do motor de cálculo (padronização de arredondamento e conversão horária).
/// </summary>
public static class HelperPayrollCalculation
{
     /// <summary>
    /// Aplica a regra oficial de arredondamento ou truncamento contábil/tributário sobre valores financeiros.
    /// NOTA DE ARQUITETURA: Elimina divergências de centavos causadas pela mistura de estratégias nativas
    /// (como <see cref="MidpointRounding.ToEven"/> vs <see cref="MidpointRounding.AwayFromZero"/>) ao centralizar
    /// a decisão de precisão em um único ponto invocado pelos Layer Supertypes do motor.
    /// </summary>
    /// <param name="value">Valor monetário ou quantitativo bruto a ser ajustado.</param>
    /// <param name="roundingShape">Estratégia de arredondamento ou truncamento aplicável (Padrão: <see cref="EPayrollRoundingShape.Standard"/>).</param>
    /// <param name="decimalPlaces">Quantidade de casas decimais de precisão (Padrão: 2 casas).</param>
    /// <returns>O valor <see cref="decimal"/> ajustado conforme a regra fiscal/contábil configurada.</returns>
    public static decimal PayrollRoundValue(
        decimal value,
        EPayrollRoundingShape roundingShape = EPayrollRoundingShape.Standard,
        int decimalPlaces = 2)
    {
        // Fast-Path: evita processamento matemático desnecessário para valores zerados
        if (value == 0m)
        {
            return 0m;
        }
        
        switch (roundingShape)
        {
            // Padrão contábil comercial: arredonda o ponto médio (0,5) para longe de zero
            case EPayrollRoundingShape.Standard:
                value = Math.Round(value, decimalPlaces, MidpointRounding.AwayFromZero);
                break;
            
            // Conformidade tributária (INSS/IRRF): trunca os dígitos excedentes sem arredondar para cima
            case EPayrollRoundingShape.Taxes:
                decimal factor = (decimal)Math.Pow(10, decimalPlaces);
                value = (Math.Truncate(value * factor) / factor);
                break;
            
            // Descarta integralmente a fração decimal mantendo apenas a parte inteira
            case EPayrollRoundingShape.ZeroDecimalPlaces:
                value = (Math.Truncate(value));
                break;

            // Preserva a precisão decimal intermediária intacta sem aplicar arredondamento
            case EPayrollRoundingShape.NoRound:    
                // It must maintain the exact value, without any rounding. 
                break;
        }

        return value;
    }

    /// <summary>
    /// Orquestra a conversão bidirecional entre horas sexagesimais (relógio: HH.MM) e horas decimais (cálculo: HH.CC)
    /// na fronteira do pipeline de liquidação.
    /// NOTA DE NEGÓCIO: Permite que empresas que exibem apontamentos no formato relógio (ex: 10,15 = 10h15min)
    /// operem internamente com precisão matemática decimal (10,25) sem poluir as fórmulas de negócio.
    /// </summary>
    /// <param name="enterprise">Configuração corporativa que determina se a exibição horária ocorre no formato relógio.</param>
    /// <param name="eventCode">Código da rubrica em processamento para validação da base de cálculo (<see cref="ECalculationBase.Hour"/>).</param>
    /// <param name="value">Valor quantitativo da referência a ser convertido.</param>
    /// <param name="conversionType">Direção da conversão (<see cref="EPayrollConversionHourAndDecimal.HourToDecimal"/> ou <see cref="EPayrollConversionHourAndDecimal.DecimalToHour"/>).</param>
    /// <returns>A referência convertida quando aplicável; caso contrário, retorna o valor original intacto.</returns>
    public static decimal ToConversionHourAndDecimal(
        PayrollEnterpriseDto enterprise,
        string eventCode,
        decimal value,
        EPayrollConversionHourAndDecimal conversionType)
    {
        // Short-Circuit: ignora imediatamente se a empresa opera em decimal nativo ou se a referência é zero
        if (!enterprise.CalculationBaseHourlyDisplayInHour || value == 0m)
        {
            return value;
        }

        // A conversão aplica-se estritamente a rubricas configuradas com base de cálculo em Horas
        bool hasConversionEventReference = enterprise.ListPayrollEvent
            .Any(w => w.EventCode.Equals(eventCode, StringComparison.OrdinalIgnoreCase) &&
                    w.CalculationBase == ECalculationBase.Hour);

        if (!hasConversionEventReference)
        {
            return value;
        }

        return conversionType switch
        {
            EPayrollConversionHourAndDecimal.HourToDecimal => value.HourToDecimal(),
            EPayrollConversionHourAndDecimal.DecimalToHour => value.DecimalToHour(),
            _ => value
        };
    }
}
