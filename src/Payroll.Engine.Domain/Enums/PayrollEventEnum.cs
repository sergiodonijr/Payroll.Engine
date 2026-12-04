namespace Payroll.Engine.Domain.Enums;

/// <summary>
/// Centraliza os enums que definem a tipagem contábil, comportamental e a base métrica dos eventos da folha.
/// </summary>
public static class PayrollEventEnum
{
    /// <summary>
    /// Classificação contábil e fiscal do impacto do evento no holerite do funcionário.
    /// </summary>
    public enum EEventType : short
    {
        /// <summary>
        /// Créditos ou vencimentos que somam ao salário bruto do trabalhador (Ex: Horas Extras, Comissões).
        /// </summary>
        Earning = 1,

        /// <summary>
        /// Valores retidos ou debitados do salário bruto (Ex: INSS, IRRF, Faltas).
        /// </summary>
        Deduction = 2,

        /// <summary>
        /// Rubricas de controle que não alteram o líquido (Ex: Base de FGTS, Salário Família para fins de teto).
        /// </summary>
        Informative = 3,

        /// <summary>
        /// Rubricas informativas utilizadas especificamente para abater bases tributárias (Ex: Dependentes para IRRF).
        /// </summary>
        InformativeDeductive = 4
    }

    /// <summary>
    /// Roteamento de execução computacional: dita qual motor ou padrão será utilizado pelo projeto para resolver o cálculo dos eventos e a fórmula em runtime.
    /// 
    /// </summary>
    public enum ECalculationType : short
    {
        /// <summary>
        /// Resolução dinâmica baseada no interpretador matemático (MathEval/NCalc) avaliando strings de fórmulas em tempo de execução.
        /// </summary>
        Formula = 1,

        /// <summary>
        /// Resolução via código estrito compilado, utilizando os contrato abstratos de Eventos (`IEventClassCompiled`) e Variáveis (`IVariableClassCompiled`) para cálculos altamente complexos ou fiscais.
        /// </summary>
        ClassCompiled = 2,

        /// <summary>
        /// Valores estáticos inseridos ou importados diretamente no holerite sem necessidade de processamento dinâmico (Ex: Pensão Alimentícia judicial fixa).
        /// </summary>
        NoFormula = 3
    } 

    /// <summary>
    /// Unidade de medida associada ao indexador de base do evento (Valor, Hora, Dia ou Unidade).
    /// </summary>
    public enum ECalculationBase : short
    {
        /// <summary>
        /// Expressa o valor monetário direto (Ex: R$ 150,00).
        /// </summary>
        Value = 1,

        /// <summary>
        /// Mensurado em escala de tempo centesimal ou sexagesimal (Ex: 220,00h ou 08:30h).
        /// </summary>
        Hour = 2,

        /// <summary>
        /// Quantitativo de dias trabalhados ou de afastamento (Ex: 30 dias de saldo de salário, 15 dias de auxílio-doença).
        /// </summary>
        Day = 3,

        /// <summary>
        /// Medida genérica para multiplicadores, vales ou quantidades físicas (Ex: 2,00 unidades de cesta básica).
        /// </summary>
        Unit = 4
    }

    /// <summary>
    /// Mapeia os códigos fortes das rubricas disponíveis na PoC, segregados por natureza contábil. (Provento, Desconto, Informativo ou Informativo Dedutor).
    /// </summary>
    public enum EPayrollEventCode : short
    {
        /// <summary>
        /// Códigos de rubricas de folha de pagamento para "Proventos"
        /// </summary>
        #region Earning
        PR001, 
        PR002, 
        PR003, 
        PR020, 
        PR030,
        PR031,
        PR050,
        #endregion

        /// <summary>
        /// Códigos de rubricas de folha de pagamento para "Descontos"
        /// </summary>
        #region Deduction
        DE001, 
        DE002,
        DE003,
        DE015, 
        DE018, 
        #endregion

        /// <summary>
        /// Códigos de rubricas de folha de pagamento para "Informativos"
        /// </summary>
        #region Informative
        IN001, 
        IN002, 
        IN003, 
        IN010, 
        IN020,         
        #endregion

        /// <summary>
        /// Códigos de rubricas de folha de pagamento para "Informativos Dedutores"
        /// </summary>
        #region Informative Deductive
        ID001, 
        ID002, 
        ID003, 
        #endregion
    }

    /// <summary>
    /// Define os prefixos estruturais de 2 caracteres que identificam a natureza jurídica da rubrica.
    /// </summary>
    public enum EPayrollEventType : short
    {
        /// <summary>
        /// Provento (Earning)
        /// </summary>
        PR,
        /// <summary>
        /// Desconto (Deduction)
        /// </summary>
        DE,
        /// <summary>
        /// Informativo (Informative)
        /// </summary>
        IN,
        /// <summary>
        /// Informativo Dedutor (Informative Deductive)
        /// </summary>
        ID
    }
}
