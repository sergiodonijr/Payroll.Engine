namespace Payroll.Engine.Infrastructure.Evaluation.Interfaces;

/// <summary>
/// Contrato de Abstração para o Motor de Avaliação Matemática e Resolução Dinâmica de Expressões.
/// NOTA DE ARQUITETURA: Este contrato funciona como uma barreira arquitetural (Boundary/Port) que isola
/// o domínio de negócio contra dependências acopladas de bibliotecas de terceiros (como NCalc). 
/// Permite trocar o interpretador de fórmulas subjacente sem impactar nenhuma regra da folha de pagamento.
/// </summary>
public interface IMathEval
{
    /// <summary>
    /// Realiza a análise sintática (Parsing), injeção de parâmetros sob demanda e execução final de uma fórmula textual.
    /// </summary>
    /// <param name="expression">A string contendo a fórmula matemática a ser avaliada (Ex: "round(VarBaseSalary * 0.1, 2)").</param>
    /// <returns>O resultado numérico computado com precisão financeira estrita.</returns>
    decimal Calculate(string expression);

    /// <summary>
    /// Método de callback acionado dinamicamente pelo interpretador para capturar o valor financeiro de um token identificador.
    /// </summary>
    /// <param name="variableName">O nome do parâmetro ou código do evento descoberto na fórmula.</param>
    /// <returns>O valor bruto ou liquidado associado à variável no contexto atual.</returns>
    decimal GetFormulaVariableValue(string variableName);    

    /// <summary>
    /// Obtém a string de fórmula bruta vinculada a uma rubrica a partir da base de conhecimento ou contexto de execução.
    /// </summary>
    /// <param name="formula">O código identificador do evento.</param>
    /// <returns>A string contendo a expressão matemática associada.</returns>
    string GetFormula(string formula);

    /// <summary>
    /// Recupera a árvore ou subfórmula interna de um evento acumulador para fins de expansão macro ou auditoria.
    /// Mantido para retrocompatibilidade semântica com motores herdados.
    /// </summary>
    string GetInternalFormula(string formula);
}
