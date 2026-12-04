namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Interfaces;

/// <summary>
/// Contrato orquestrador para a fábrica (Factory Pattern) de classes especialistas compiladas.
/// Responsável por validar a existência e instanciar polimorficamente componentes do tipo <see cref="IEventClassCompiled"/>.
/// </summary>
public interface IBaseFactoryEventClassCompiled
{
    /// <summary>
    /// Instancia e encapsula a classe concreta de cálculo especialista correspondente ao escopo do evento atual.
    /// </summary>
    /// <returns>Uma implementação isolada e tipada de <see cref="IEventClassCompiled"/>.</returns>
    IEventClassCompiled CreaterInstanceEventClassCompiled();

    /// <summary>
    /// Avalia sintaticamente e estruturalmente se o código do evento fornecido possui um componente executável compilado correspondente no motor.
    /// </summary>
    /// <param name="eventCode">Código fortemente tipado do evento obtido via Enum da folha.</param>
    /// <returns><c>true</c> se a classe compilada especialista existir no ecossistema; caso contrário, <c>false</c>.</returns>
    bool IsValidEventClassCompiled(EPayrollEventCode eventCode);
}
