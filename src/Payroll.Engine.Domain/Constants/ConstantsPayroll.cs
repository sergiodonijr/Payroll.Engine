namespace Payroll.Engine.Domain.Constants;

/// <summary>
/// Centraliza as constantes gramaticais, bases matemáticas e padrões sintáticos unificados 
/// do ecossistema do Motor de Cálculo de Folha de Pagamento.
/// </summary>
public static class ConstantsPayroll
{
    #region Accounting Standards and Calendar Bases

    // Estes parâmetros ditam as bases operacionais padrão utilizadas para cálculos proporcionais
    // (ex: admissões no mês, conversões de salário-hora) independentemente do tamanho real do mês comercial.
    public const int StandardDaysInWeek = 7;
    public const int StandardDaysInFortnight = 15;
    public const int StandardDaysInMonth = 30;
    public const int StandardTotalMonthsPerYear = 12;
    public const int StandardDaysInYear = 365;
    public const int StandardMonthlyWorkHours = 220;
    public const int NumberThree = 3;

    #endregion  

    #region Regex Patterns
    
    /// <summary>
    /// Prefixos que determinam a natureza jurídica do evento da folha (Tipo do Evento):
    /// PR = Earnings (Provento) | DE = Deductions (Desconto) | IN = Informative | ID = Informative Deductive
    /// </summary>
    public const string RegexEventPrefixGroup = "(PR|DE|IN|ID)";

    /// <summary>
    /// Validação estrita (Exact Match) para identificadores únicos de eventos.
    /// Exemplos válidos: PR001, DE123, IN999, PR001R (Versão de Referência).
    /// O grupo final permite um sufixo 'R' opcional para acionar o modo de valor de referência (ex: horas/dias em vez do valor financeiro).
    /// </summary>
    public const string RegexPayrollEventExact = $@"^{RegexEventPrefixGroup}\d{{3}}[R]{{0,1}}$";

    /// <summary>
    /// Captura isolada de tokens de eventos embutidos dentro de strings complexas de fórmulas matemáticas dinâmicas.
    /// Utiliza lookbehind e lookahead negativos para eliminar falsos positivos de textos adjacentes ou variáveis alfanuméricas.
    /// Exemplo: Em "VarHourlySalary * PR001 + 50", extrai exatamente "PR001".
    /// </summary>
    public const string RegexPayrollEventContains = $@"(?<![A-Za-z0-9]){RegexEventPrefixGroup}\d{{3}}R?(?![A-Za-z0-9])";

    /// <summary>
    /// Determina se o início de um bloco de texto específico corresponde a uma assinatura padrão de evento de folha.
    /// Utilizado principalmente para roteamento semântico, tokenização estrutural e processamento de fluxo.
    /// </summary>
    public const string RegexPayrollEventStartsWith = $@"^{RegexEventPrefixGroup}\d{{3}}";

    /// <summary>
    /// Prefixo exato identificador de variáveis globais de folha de pagamento na gramática de parsing.
    /// Utilizado para discriminar tokens de variáveis do sistema contra identificadores de eventos de holerite.
    /// </summary>
    public const string RegexPayrollVariableExact = $@"^Var[a-zA-Z0-9]+$";

    #endregion


    #region Masks and Operational Metadata

    /// <summary>
    /// Máscara visual padrão para representação de entrada de dados e vínculos com sistemas legados.
    /// </summary>
    public const string MaskPayrollEvent = "XX000";

    /// <summary>
    /// Constantes de suporte à gramática de mapeamento e identificação de referências contábeis.
    /// </summary>
    public const string MaskPayrollEventReference = "XX000R";
    public const string SuffixPayrollEventReference = "R";   

    public const int FirstDayOfMonth = 1;
    public const int DaysInFebruaryLeapYear = 29;
    public const int DaysInLongMonth = 31;

    #endregion  
}