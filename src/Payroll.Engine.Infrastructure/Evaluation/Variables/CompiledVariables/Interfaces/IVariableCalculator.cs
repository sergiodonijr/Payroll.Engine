namespace Payroll.Engine.Infrastructure.Evaluation;

/// <summary>
/// Abstração base (Strategy Pattern) para implementações dedicadas ou dinâmicas de cálculo de variáveis de folha.
/// </summary>
public interface IVariableCalculator
{
    /// <summary>
    /// Processa a regra matemática/computacional de uma varíavel específica baseado nos dados fornecidos via constructor e no estado atual da folha.
    /// </summary>
    ReturnVariableCalculatorDto Calculate();
}