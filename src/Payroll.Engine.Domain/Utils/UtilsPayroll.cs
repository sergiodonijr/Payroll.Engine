using System.Text.RegularExpressions;

namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Provedor utilitário puro e estático para roteamento, tokenização e validação sintática da Folha de Pagamento.
/// NOTA DE ARQUITETURA: Hospedado no Domain para permitir consumo global por todas as camadas (Application, Infrastructure, Tests)
/// sem introduzir acoplamentos cíclicos ou dependências de I/O.
/// </summary>
public static class UtilsPayroll
{
    /// <summary>
    /// Avalia se uma string corresponde exatamente ao identificador único e isolado de um evento da folha (Exact Match).
    /// </summary>
    public static bool IsPayrollEvent(string eventCode)
    {
        if (string.IsNullOrWhiteSpace(eventCode))
        {
            return false;
        }

        string pattern = ConstantsPayroll.RegexPayrollEventExact;

        return Regex.IsMatch(eventCode, pattern);
    }

    /// <summary>
    /// Varre strings ou expressões matemáticas complexas à procura de quaisquer códigos de rubricas embutidos.
    /// Utilizado pelo motor de cálculo para identificar dependências de variáveis textuais antes do parsing do NCalc.
    /// </summary>
    public static bool ContainsPayrollEvent(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string pattern = ConstantsPayroll.RegexPayrollEventContains;

        return Regex.IsMatch(text, pattern);
    }

    /// <summary>
    /// Determina se o código representa um evento de "Referência" (marcado com o sufixo 'R').
    /// Eventos de referência indicam que o motor deve extrair o indexador quantitativo informado (ex: quantidade de horas)
    /// em vez do valor monetário liquidado da rubrica.
    /// </summary>
    public static bool IsPayrollEventReference(string eventCode)
    {
        if (string.IsNullOrWhiteSpace(eventCode) || eventCode.Length != ConstantsPayroll.MaskPayrollEventReference.Length)
        {
            return false;
        }

        string suffixToken  = eventCode.Substring(eventCode.Length - 1);

        return suffixToken == ConstantsPayroll.SuffixPayrollEventReference;
    }

    /// <summary>
    /// Extrai o prefixo do código de rubrica, removendo o sufixo de referência (quando aplicável) e retornando apenas o identificador raiz.
    /// </summary>
    public static string IsPayrollEventRoot(string eventCode)
    {
        if (!IsPayrollEvent(eventCode) || eventCode.Length < ConstantsPayroll.MaskPayrollEvent.Length)
        {
            return eventCode;
        }

        return eventCode[..ConstantsPayroll.MaskPayrollEvent.Length];
    }    

    /// <summary>
    /// Valida sintaticamente se um token de string obedece à gramática padrão de variáveis da folha.
    /// </summary>
    /// <param name="variableCode">Código do token a ser analisado.</param>
    /// <returns><c>true</c> se possuir o prefixo regulamentar; caso contrário, <c>false</c>.</returns>
    /// <remarks>
    /// Centraliza a regra léxica do domínio para reaproveitamento tanto por componentes de infraestrutura 
    /// quanto pelas camadas de validação do FluentValidation sem gerar acoplamento cíclico.
    /// </remarks>
    public static bool IsPayrollVariable(string variableCode)
    {
        if (string.IsNullOrWhiteSpace(variableCode))
        {
            return false;
        }

        string pattern = ConstantsPayroll.RegexPayrollVariableExact;
        return Regex.IsMatch(variableCode, pattern);
    }

    /// <summary>
    /// Ordena dinamicamente qualquer coleção de rubricas seguindo a precedência contábil e fiscal obrigatória:
    /// 1º Proventos (PR) -> 2º Descontos (DE) -> 3º Informativos (IN) -> 4º Informativos Dedutores (ID),
    /// aplicando ordenação alfabética crescente pelo código do evento dentro de cada grupo.
    /// NOTA DE ARQUITETURA: Utiliza Generics <T> e Delegates (Func<T, string>) para desacoplar a regra 
    /// de ordenação de qualquer DTO ou Entidade específica, evitando alocações intermediárias no Heap.
    /// </summary>
    public static List<T> OrderPayrollEventByEventType<T>(
        List<T> items,
        Func<T, string> getEventCode)
    {
        if (items is null || items.Count == 0)
        {
            return items ?? [];
        }

        const string eventTypePR = nameof(PayrollEventEnum.EPayrollEventType.PR);
        const string eventTypeDE = nameof(PayrollEventEnum.EPayrollEventType.DE);
        const string eventTypeIN = nameof(PayrollEventEnum.EPayrollEventType.IN);
        const string eventTypeID = nameof(PayrollEventEnum.EPayrollEventType.ID);

        return [.. items
            .OrderBy(item =>
            {
                var eventCode = getEventCode(item);
                if (string.IsNullOrEmpty(eventCode) || eventCode.Length < 2)
                {
                    return 4;
                }

                return eventCode[..2] switch
                {
                    eventTypePR => 0,
                    eventTypeDE => 1,
                    eventTypeIN => 2,
                    eventTypeID => 3,
                    _ => 4
                };
            })
            .ThenBy(item => getEventCode(item))];
    }
}
