namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Motor de execução estático (Execution Engine) especializado para rubricas nativas.
/// Garante a aplicação rígida do ciclo de vida computacional de qualquer classe que assine o contrato compilado.
/// </summary>
public class EventClassCompiledCalculator
{
    /// <summary>
    /// Orquestra sequencialmente os ganchos de ciclo de vida de uma rubrica, 
    /// forçando a limpeza de registradores antes de disparar o cálculo da regra de negócio.
    /// </summary>
    /// <param name="eventClassCompiled">A instância polimórfica do evento a ser processado.</param>
    /// <returns>Um <see cref="ReturnEventCalculatorDto"/> contendo o snapshot financeiro final e consolidado.</returns>
    /// <remarks>
    /// Este método atua como uma barreira arquitetural de Inversão de Controle (IoC), impedindo 
    /// que classes especialistas herdeiras retenham lógicas de estado sujas (Dirty States) entre loops de funcionários.
    /// </remarks>
    public static ReturnEventCalculatorDto CalculatorClassCompiled(IEventClassCompiled eventClassCompiled)
    {
        // 1. Aplica o Short-Circuit de segurança zerando propriedades ou buffers na Heap de memória
        eventClassCompiled.ResetPropertiesValue();

        // 2. Dispara a execução polimórfica da regra de cálculo estrita do evento
        return eventClassCompiled.Calculate();
    }
}
