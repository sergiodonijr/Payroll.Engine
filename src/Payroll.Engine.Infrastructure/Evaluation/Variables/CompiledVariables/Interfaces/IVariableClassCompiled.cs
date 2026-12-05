namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Interfaces;

/// <summary>
/// Contrato e ciclo de vida para o polimorfismo das classes especialistas de cálculo de variáveis (ClassCompiled).
/// Gerencia o reset de estado, computação e exposição de resultados para o interpretador.
/// </summary>
public interface IVariableClassCompiled
{
    void SetValue(decimal value);

    /// <summary>
    /// Executa o núcleo da regra de negócio computacional da variável compilada.
    /// </summary>
    /// <returns>Um <see cref="ReturnVariableCalculatorDto"/> contendo o processamento final.</returns>    
    ReturnVariableCalculatorDto Calculate();

    /// <summary>
    /// Restaura o estado primitivo da propriedade interna (Value) 
    /// antes do início de um novo ciclo de cálculo, prevenindo efeitos colaterais de vazamento de memória (Memory Leak).
    /// </summary>
    void ResetPropertiesValue();

    /// <summary>
    /// Recupera de forma inteligente o valor de uma determinada propriedade baseado no sufixo do token lido pelo interpretador.
    /// </summary>
    /// <returns>O valor decimal correspondente.</returns>
    decimal GetVariableValue();

    /// <summary>
    /// Obtém o snapshot atual do resultado do processamento sem forçar uma recomputação da regra de negócio.
    /// </summary>
    /// <returns>As métricas armazenadas em <see cref="ReturnVariableCalculatorDto"/>.</returns>  
    ReturnVariableCalculatorDto GetVariableCalculatorResult();    
}