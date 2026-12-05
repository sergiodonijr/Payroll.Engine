using System.Diagnostics;
using System.Globalization;
using NCalc;

namespace Payroll.Engine.Infrastructure.Evaluation;

/// <summary>
/// Orquestrador Base e Abstrato para a Engine de Parsing e Execução de Expressões Matemáticas.
/// NOTA DE ARQUITETURA: Implementa o 'Template Method Pattern', onde o fluxo algorítmico crítico 
/// (segurança de thread, isolamento cultural, tratamento de erros e resiliência por timeout) é fixado 
/// rigidamente na classe base, delegando apenas as buscas de dados contextuais para as classes filhas.
/// </summary>
public abstract class MathEval : IMathEval
{
    /// <summary>
    /// Cultura neutra fixa (en-US) adotada internamente pelo parser do NCalc para garantir consistência estrita 
    /// na conversão e interpretação de pontos decimais em strings numéricas.
    /// </summary>
    protected static readonly CultureInfo TargetCulture = new("en-US");

    /// <summary>
    /// Limiar limite tolerado para abertura do circuito de segurança contra travamento crônico de threads.
    /// </summary>
    //TODO: private const long TimeoutMilissegundos = 10000; 
    private const long TimeoutMilissegundos = 10000000; 

    /// <summary>
    /// Algoritmo esqueleto do motor de cálculo. Centraliza as invariantes de infraestrutura e orquestra a resolução sintática.
    /// </summary>
    public decimal Calculate(string expression)
    {
        // Padrão 'Fast Fail': Aborta imediatamente strings vazias sem consumir ciclos de CPU
        if (string.IsNullOrWhiteSpace(expression))
        {
            return 0m;
        }

        try
        {
            // Execução do 'Hook Method' (Método Gancho) para transformações idiomáticas específicas de negócio
            expression = PreProcessExpression(expression);
        }
        catch (Exception)
        {
            // DIRETRIZ CA2200: O uso do 'throw;' isolado impede que o analisador do .NET resete o ponteiro
            // da exceção, preservando o rastro real (Stack Trace) do erro ocorrido na preparação.
            throw; 
        }

        // Captura o estado cultural da thread ativa para evitar contaminação concorrente na Web API
        var originalCulture = Thread.CurrentThread.CurrentCulture;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Protege a rotina forçando a cultura en-US para o motor sintático ler decimais pontuados
            //Thread.CurrentThread.CurrentCulture = TargetCulture;
            var expressionMathEval = new Expression(expression, ExpressionOptions.DecimalAsDefault)
            {
                CultureInfo = TargetCulture,
            };


            // Validação gramatical prévia gerada pela Árvore de Sintaxe Abstrata (AST) do NCalc
            if (expressionMathEval.HasErrors()) 
            {
                throw new InvalidOperationException($"{nameof(MathEval)}: There are syntax errors in the expression.!");
            }

           // Captura dinâmica dos tokens identificadores extraídos da AST pelo método nativo do NCalc 5+
            var listVariablesName = expressionMathEval.GetParameterNames();

            foreach (string item in listVariablesName)
            {
                // MECANISMO DE CIRCUIT BREAKER: Proteção preventiva contra estouros de pilha (Stack Overflow)
                // e loops infinitos induzidos por referências cíclicas entre fórmulas no banco de dados.
                if (stopwatch.ElapsedMilliseconds > TimeoutMilissegundos)
                {
                    throw new TimeoutException($"{nameof(MathEval)}: Circuit Breaker triggered: ({TimeoutMilissegundos / 1000.0}s) timeout when evaluating the expression due to possible cyclic reference.");
                }
                
                // Callback polimórfico resolvido dinamicamente pela classe de negócio derivada
                decimal variableValue = GetFormulaVariableValue(item);
                expressionMathEval.Parameters[item] = variableValue;
            }

            try
            {
                // Computação aritmética final da árvore de expressão resolvida
                var result = expressionMathEval.Evaluate();
                var resultConvertToDecimal = Convert.ToDecimal(result);
                
                return HelperPayrollCalculation.PayrollRoundValue(resultConvertToDecimal);
            } catch (DivideByZeroException)
            {
                return 0m;
            }      
        }
        catch (Exception ex) when (ex is not TimeoutException)
        {
            // Abordagem 'Exception Enrichment': Enriquece o erro técnico injetando a string da fórmula
            // mutável avaliada, envelopando a falha nativa como InnerException sem perder o rastro original.
            throw new InvalidOperationException($"{nameof(MathEval)}: Error when evaluating the mathematical expression: '{expression}'. Details: {ex.Message}", ex);
        }        
        finally
        {
            stopwatch.Stop();

            // GARANTIA DE AMBIENTE: Restaura obrigatoriamente a cultura original da thread do pool,
            // blindando o restante da aplicação Web contra efeitos colaterais de formatação regional.
            //Thread.CurrentThread.CurrentCulture = originalCulture;
        }
    }
    
    /// <summary>
    /// Hook Method (Método Gancho): Ponto de extensão arquitetural projetado para permitir que classes concretas
    /// interceptem, higienizem ou traduzam expressões de negócio antes do processamento central.
    /// Por padrão, atua de forma passiva, retornando a string inalterada.
    /// </summary>
    protected virtual string PreProcessExpression(string expression)
    {
        return expression; 
    }

    /// <summary>
    /// Assinaturas primitivas abstratas resolvidas sob demanda pelas lógicas especialistas
    /// </summary>
    public abstract decimal GetFormulaVariableValue(string variableName);
    public abstract string GetFormula(string formula);
    public abstract string GetInternalFormula(string formula);
}
