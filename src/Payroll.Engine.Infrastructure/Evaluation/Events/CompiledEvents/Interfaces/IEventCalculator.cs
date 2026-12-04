namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Interfaces;

/// <summary>
/// Abstração base (Strategy Pattern) para implementações dedicadas ou dinâmicas de cálculo de eventos de folha.
/// </summary>
public interface IEventCalculator
{
    /// <summary>
    /// Processa a regra matemática/computacional de um evento específico baseado nos dados fornecidos via constructor e no estado atual da folha.
    /// </summary>
    ReturnEventCalculatorDto Calculate();
}
