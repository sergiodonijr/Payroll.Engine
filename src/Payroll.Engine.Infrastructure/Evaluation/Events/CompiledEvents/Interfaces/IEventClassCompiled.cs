namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Interfaces;

/// <summary>
/// Contrato e ciclo de vida para o polimorfismo das classes especialistas de cálculo de eventos (ClassCompiled).
/// Gerencia o reset de estado, computação e exposição de resultados para o interpretador.
/// </summary>
public interface IEventClassCompiled
{
    void SetReference(decimal value);
    
    void SetValue(decimal value);

    void SetIsProcessed(bool value);

    /// <summary>
    /// Executa o núcleo da regra de negócio computacional da rubrica compilada.
    /// </summary>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> contendo o estado financeiro e de processamento final.</returns>    
    ReturnEventCalculatorDto Calculate();

    /// <summary>
    /// Restaura o estado primitivo das propriedades internas (Reference, Value e IsProcessed) 
    /// antes do início de um novo ciclo de cálculo, prevenindo efeitos colaterais de vazamento de memória (Memory Leak).
    /// </summary>
    void ResetPropertiesValue();

    /// <summary>
    /// Recupera de forma inteligente o valor de uma determinada propriedade baseado no sufixo do token lido pelo interpretador.
    /// </summary>
    /// <returns>O valor decimal correspondente (ex: retorna a Referência se o token for 'PR001R' ou o Valor se for 'PR001').</returns>
    decimal GetEventValue();
   
     /// <summary>
    /// Obtém o snapshot atual do resultado do processamento sem forçar uma recomputação da regra de negócio.
    /// </summary>
    /// <returns>As métricas armazenadas em <see cref="ReturnEventCalculatorDto"/>.</returns>  
    ReturnEventCalculatorDto GetEventCalculatorResult();
}