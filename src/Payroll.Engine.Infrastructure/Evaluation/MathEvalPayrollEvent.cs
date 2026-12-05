using System.Diagnostics;
using System.Globalization;
using NCalc;

namespace Payroll.Engine.Infrastructure.Evaluation;

/// <summary>
/// Implementação Concreta e Especializada do motor de avaliação matemática dinâmica baseado em NCalc adaptado para o contexto do Domínio de Folha de Pagamento.
/// NOTA DE ARQUITETURA: Esta classe materializa o desacoplamento de negócio. Ela isola os modelos 
/// e utilitários da Folha (UtilsPayroll) nesta camada específica, mantendo a classe abstrata pai puramente matemática 
/// e reutilizável por outros módulos (como Fiscal ou Benefícios) sem herança de peso morto.
/// </summary>
public class MathEvalPayrollEvent(PayrollCalculationDataDto payrollCalculationData) : MathEval
{
    private readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData ?? throw new ArgumentNullException(nameof(payrollCalculationData));
    private readonly PayrollEnterpriseDto _enterprise = payrollCalculationData.Enterprise ?? throw new ArgumentNullException(nameof(payrollCalculationData.Enterprise));
    private readonly PayrollEmployeeDto _employee = payrollCalculationData.Employee ?? throw new ArgumentNullException(nameof(payrollCalculationData.Employee));    
    private readonly EmployeePaySlipDto _paySlip = payrollCalculationData.EmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.EmployeePaySlip));    
    private readonly List<EmployeePaySlipDto> _listPaySlipEmployee = payrollCalculationData.ListEmployeePaySlip ?? throw new ArgumentNullException(nameof(payrollCalculationData.ListEmployeePaySlip));

    private const long TimeoutMilissegundos = 10000;
    private const int MaxExpandedFormulaLength = 2000;
    
    /// <summary>
    /// Sobrescrita do Hook Method: Intercepta a expressão textual para traduzir códigos de eventos 
    /// corporativos em suas respectivas fórmulas matemáticas antes de enviar ao avaliador central.
    /// </summary>
    protected override string PreProcessExpression(string expression)
    {
        // Promoveu o workaround antigo a uma regra isolada e protegida pelas validações RegExp do domínio
        if (UtilsPayroll.IsPayrollEvent(expression) || UtilsPayroll.ContainsPayrollEvent(expression))
        {
            return GetFormula(expression);
        }

        return expression; 
    }

    /// <summary>
    /// Resolve dinamicamente o valor numérico de qualquer identificador (rubrica ou variável) 
    /// extraído da Árvore de Sintaxe Abstrata (AST) pelo motor NCalc durante a avaliação da fórmula.
    /// </summary>
    /// <param name="variableName">Nome exato do token encontrado na expressão (Ex: <c>PR001</c>, <c>PR020R</c>, <c>VarBaseSalary</c>).</param>
    /// <returns>O valor decimal calculado ou recuperado do contexto atual da folha; retorna <c>0m</c> para tokens vazios.</returns>
    public override decimal GetFormulaVariableValue(string variableName)        
    {
        if (string.IsNullOrWhiteSpace(variableName))
        {
            return 0m;
        }
        
        // Roteamento 1: O Token identificado é uma rubrica/evento de folha (Ex: PR001, DE015, PR020R)
        if (UtilsPayroll.IsPayrollEvent(variableName))
        {
            bool isReferenceEvent = UtilsPayroll.IsPayrollEventReference(variableName);
            string rootEventCode = UtilsPayroll.IsPayrollEventRoot(variableName);

            var currentPayrollEvent = _enterprise.ListPayrollEvent
                .FirstOrDefault(w => w.EventCode.Equals(rootEventCode, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"{nameof(MathEvalPayrollEvent)}: Event '{rootEventCode}' not found in the current context.");

            var paySlipEvent = _listPaySlipEmployee
                .FirstOrDefault(w => w.EventCode.Equals(rootEventCode, StringComparison.OrdinalIgnoreCase));

            // Fast-Path: Se o evento já foi processado no holerite na ordem contábil, reaproveita o valor/referência em memória
            if (paySlipEvent is not null && paySlipEvent.IsProcessed)
            {
                return isReferenceEvent ? paySlipEvent.EventReference : paySlipEvent.EventValue;
            }              
            
            // Cenário A: O evento depende de uma classe compilada (Strategy Pattern)
            if (currentPayrollEvent.CalculationType == ECalculationType.ClassCompiled)
            {
                var eventClassCompiled = new EventClassCompiled(rootEventCode, _payrollCalculationData);

                if (isReferenceEvent)
                {
                    return eventClassCompiled.GetEventCalculatorResult().Reference;
                }
            
                return eventClassCompiled.GetEventValue();
            }                

            // Cenário B: O evento é calculado por fórmula
            if (currentPayrollEvent.CalculationType == ECalculationType.Formula)
            {
                if (currentPayrollEvent.Formula.Contains(rootEventCode, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"{rootEventCode}: The event cannot be inside the formula itself, please check!");
                }

                return isReferenceEvent
                    ? (paySlipEvent?.EventReference ?? 0m)
                    : Calculate(currentPayrollEvent.Formula);
            }
                    
            // Cenário C: O evento não possui fórmula (valor/referência apontado manualmente)
            if (currentPayrollEvent.CalculationType == ECalculationType.NoFormula && paySlipEvent is not null)
            {
                return isReferenceEvent 
                    ? paySlipEvent.EventReference 
                    : paySlipEvent.EventValue;
            }

            return 0m;
        }

        // Roteamento 2: O Token é uma variável de contexto de sistema (Ex: VarBaseSalary, VarContractualHours)
        var returnVariableCalculated = new VariableCalculator(variableName, _paySlip, _payrollCalculationData)
            .Calculate();

        return returnVariableCalculated.Value;
    }

    /// <summary>
    /// Expande recursivamente subfórmulas de eventos referenciados dentro da expressão principal, 
    /// com proteção por Circuit Breaker contra referências cíclicas.
    /// </summary>
    public override string GetFormula(string formula)
    {

        if (string.IsNullOrEmpty(formula))
        {
            throw new ArgumentException($"{nameof(MathEvalPayrollEvent)}: Invalid formula identifier.");
        }

        string formulaTemp = string.Empty;
        string formulaResult = string.Empty;

        var stopwatch = Stopwatch.StartNew();

        try
        {
            do
            {
                if (stopwatch.ElapsedMilliseconds > TimeoutMilissegundos || formulaTemp.Length > MaxExpandedFormulaLength)
                {
                    throw new TimeoutException($"{nameof(MathEval)}: Circuit Breaker triggered: ({TimeoutMilissegundos / 1000.0}s) timeout when evaluating the expression due to possible cyclic reference.: {formula}");
                }

                if (string.IsNullOrEmpty(formulaTemp))
                {
                    formulaTemp = formula;
                }
                else
                {
                    formulaTemp = formulaResult;
                }

                formulaResult = GetInternalFormula(formulaTemp);

            } while (formulaResult != formulaTemp);

            if (!string.IsNullOrEmpty(formulaTemp))
            {
                formula = formulaTemp;
            }
        }
        finally
        {
            stopwatch.Stop();
        }

        return formula;
    }
    
    /// <summary>
    /// Realiza uma passagem léxica pela AST do NCalc substituindo tokens de eventos do tipo Fórmula 
    /// por suas respectivas subexpressões envoltas em parênteses.
    /// </summary>
    public override string GetInternalFormula(string formula)
    {
        try
        {
            // Protege a rotina forçando a cultura en-US para o motor sintático ler decimais pontuados
            var expressionMathEval = new Expression(formula, ExpressionOptions.DecimalAsDefault)
            {
                CultureInfo = TargetCulture,
            };

            // Validação gramatical prévia gerada pela Árvore de Sintaxe Abstrata (AST) do NCalc
            if (expressionMathEval.HasErrors()) 
            {
                string errorFormula = expressionMathEval.Error?.Message ?? "Unknown syntax error";                
                throw new InvalidOperationException($"{nameof(MathEval)}: There are syntax errors in the formula: {formula} - error(s): {errorFormula}");
            }

            var listVariablesName = expressionMathEval.GetParameterNames();

            foreach (string item in listVariablesName)
            {
                if (UtilsPayroll.IsPayrollEvent(item))
                {
                    var enterpriseObj = _enterprise.ListPayrollEvent
                        .FirstOrDefault(f => f.EventCode.Equals(item));
                        
                    if (enterpriseObj is not null && enterpriseObj.CalculationType == ECalculationType.Formula)
                    {
                        string formulaEvent = enterpriseObj.Formula;

                        if (!UtilsPayroll.IsPayrollEventReference(item))
                        {
                            formula = formula.Replace(item, $"({formulaEvent})");
                        }                    
                    }                    
                }
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException($"{ex.Message}: {formula}", ex);
        }     

        return formula;
    }
}
