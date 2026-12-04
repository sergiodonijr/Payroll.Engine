namespace Payroll.Engine.Domain.Enums;

/// <summary>
/// Centraliza o dicionário de variáveis de ambiente e parâmetros biométricos/contratuais 
/// suportados nativamente pelo interpretador de fórmulas dinâmicas (MathEval/NCalc).
/// </summary>
public static class PayrollVariableEnum
{
    /// <summary>
    /// Identificadores fortes das variáveis dinâmicas injetadas em tempo de execução.
    /// NOTA DE ARQUITETURA: O uso de 'nameof()' sobre este enum elimina magic strings na resolução 
    /// de parâmetros do NCalc e garante segurança em tempo de compilação.
    /// </summary>    
    public enum EPayrollVariableCode : short 
    {
        /// <summary>
        /// Salário contratual base do colaborador (Mensal ou Valor-Hora).
        /// </summary>        
        VarBaseSalary,

         /// <summary>
         /// Salário calculado/proporcional da competência (ex: extraído do evento PR001 no holerite.
         /// </summary>
        VarCurrentSalary,        
        
        /// <summary>
        /// Carga horária contratual regulamentar mensal (Ex: 220h, 180h).
        /// </summary>
        VarContractualHours,

        /// <summary>
        /// Referência (quantidade/horas/dias/percentual) apontada manualmente no evento atual do holerite.
        /// </summary>
        VarReportedReference,

        /// <summary>
        /// Valor ou quantidade informada/apontada manualmente no lançamento da competência.
        /// </summary>
        VarReportedValue,

        /// <summary>
        /// Quantidade padrão de dias do mês contábil (Ex: 30 dias).
        /// </summary>
        VarStandardDaysInMonth,
    }
}
