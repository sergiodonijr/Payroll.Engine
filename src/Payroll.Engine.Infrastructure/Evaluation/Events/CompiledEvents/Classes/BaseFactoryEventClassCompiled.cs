namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Fábrica abstrata base projetada sob o Open-Closed Principle (OCP).
/// Centraliza o fluxo de orquestração interna e delega a criação e validação 
/// de instâncias de rubricas compiladas para as especializações herdeiras.
/// </summary>
/// <param name="eventCode">Código regulamentar do evento associado ao ciclo de vida da fábrica.</param>
/// <param name="payrollCalculationData">Contexto compartilhado em memória contendo os dados do colaborador, empresa e holerite.</param>
public abstract class 
    BaseFactoryEventClassCompiled(EPayrollEventCode eventCode, 
    PayrollCalculationDataDto payrollCalculationData) : IBaseFactoryEventClassCompiled
{
    /// <summary>
    /// Código do evento fortemente tipado associado à instância atual da fábrica.
    /// </summary>    
    protected readonly EPayrollEventCode _eventCode = eventCode;
    protected readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData;

    /// <summary>
    /// Orquestra a resolução e o ciclo de vida do evento compilado. 
    /// Este método é selado logicamente contra alterações de código (Core Engine), 
    /// transferindo manutenções de catálogo puramente para as regras dos métodos abstratos.
    /// </summary>
    /// <returns>Uma instância válida que implementa <see cref="IEventClassCompiled"/>.</returns>
    /// <exception cref="InvalidOperationException">Disparada caso o código do evento não possua um mapeamento de classe concreto correspondente.</exception>
    protected IEventClassCompiled GetInstanceEventClassCompiled()
    {
        if (IsValidEventClassCompiled(_eventCode))
        {
            return CreaterInstanceEventClassCompiled();
        }

        throw new InvalidOperationException($"No event class is defined for event code '{_eventCode}'.");    
    }

    /// <summary>
    /// Abstração fabril responsável por instanciar fisicamente a classe correspondente ao evento (ex: new PR001Event()).
    /// </summary>
    public abstract IEventClassCompiled CreaterInstanceEventClassCompiled();

    /// <summary>
    /// Valida de forma polimórfica se o código do evento informado possui suporte ativo nas definições de compilação do sistema.
    /// </summary>
     public abstract bool IsValidEventClassCompiled(EPayrollEventCode eventCode);    
}
