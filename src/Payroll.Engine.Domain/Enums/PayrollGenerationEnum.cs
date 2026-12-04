namespace Payroll.Engine.Domain.Enums;

/// <summary>
/// Centraliza os enums relacionados ao contexto cronológico e operacional de geração do fechamento da folha.
/// </summary>
public static class PayrollGenerationEnum
{
    /// <summary>
    /// Define a modalidade e o escopo temporal do fechamento da folha de pagamento atual.
    /// Funciona como chave seletora para filtros de rubricas e parametrizações de encargos sociais.
    /// </summary>
    public enum EPayrollGenerationMode : short
    {
        /// <summary>
        /// Processamento antecipado de parte do salário contratual (Ex: Geralmente 40% do salário bruto).
        /// </summary>
        Advance = 1,

        /// <summary>
        /// Folha de pagamento principal (competência cheia), consolidando todos os proventos, descontos mensais e médias de adicionais.
        /// </summary>
        Monthly = 2,

        /// <summary>
        /// Recibo de gozo de férias. Exige cálculo antecipado de 1/3 constitucional, médias de variáveis e tributação exclusiva.
        /// </summary>
        Vacation = 3,

        /// <summary>
        /// Cálculo de desligamento do funcionário. Consolida verbas rescisórias proporcionais (aviso prévio, 13o, férias vencidas/proporcionais) e quitação de obrigações fiscais.
        /// </summary>
        Termination  = 4
    }

    /// <summary>
    /// Determina a unidade de medida do contrato de trabalho, regulando a fórmula de conversão e apuração do salário-hora.
    /// </summary>
    public enum ESalaryType : short
    {
        /// <summary>
        /// Trabalhador Mensalista: Remuneração baseada na jornada cheia acordada, independente do número de dias do mês civil (Ex: Base de 30 dias fixos).
        /// </summary>
        Monthly = 1,

        /// <summary>
        /// Trabalhador Horista: Salário apurado estritamente pela multiplicação das horas efetivamente trabalhadas pelo valor nominal da hora contratual.
        /// </summary>
        Hourly = 2,

        /// <summary>
        /// Trabalhador Diarista: Remuneração calculada por dia de serviço prestado, alterando a mecânica de cálculo do DSR (Descanso Semanal Remunerado).
        /// </summary>
        Daily = 3
    }

    /// <summary>
    /// Arredondamento da folha de pagamento, determinando a forma como os valores são arredondados para cima ou para baixo.
    /// </summary>
    public enum EPayrollRoundingShape : short
    {
        // Padrão: Arredondamento convencional (0,5 para cima, abaixo de 0,5 para baixo)
        Standard = 0,
        // Impostos: Arredondamento específico para cálculos de impostos, seguindo regras fiscais. (o valor é concatenado com a flag de arredondamento da rubrica)
        Taxes = 1,
        // Sem arredondamento: Mantém o valor exato, sem arredondar para cima ou para baixo.
        NoRound = 2,
        // Arredondamento sem casas decimais: Arredonda o valor para o inteiro mais próximo, eliminando casas decimais.
        ZeroDecimalPlaces = 3
    }

    /// <summary>
    /// Define a direção da conversão entre horas e decimais, regulando a forma como os valores são interpretados e convertidos.
    /// </summary>
    public enum EPayrollConversionHourAndDecimal
    {
        // Conversão de horas para decimal: Converte o valor em horas para o formato decimal correspondente.
        HourToDecimal = 1,
        // Conversão de decimal para horas: Converte o valor em decimal para o formato de horas correspondente.
        DecimalToHour = 2
    }    
}
