using static Payroll.Engine.Domain.Enums.PayrollVariableEnum;

namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Interfaces;

/// <summary>
/// Contrato orquestrador para a fábrica (Factory Pattern) de classes especialistas compiladas.
/// Responsável por validar a existência e instanciar polimorficamente componentes do tipo <see cref="IVariableClassCompiled"/>.
/// </summary>
public interface IBaseFactoryVariableClassCompiled
{
    /// <summary>
    /// Instancia e encapsula a classe concreta de cálculo especialista correspondente ao escopo do evento atual.
    /// </summary>
    /// <returns>Uma implementação isolada e tipada de <see cref="IVariableClassCompiled"/>.</returns>
    IVariableClassCompiled CreaterInstanceVariableClassCompiled();

    /// <summary>
    /// Avalia sintaticamente e estruturalmente se o código da variável fornecida possui um componente executável compilado correspondente no motor.
    /// </summary>
    /// <param name="variableCode">Código fortemente tipado da variável obtido via Enum da folha.</param>
    /// <returns><c>true</c> se a classe compilada especialista existir no ecossistema; caso contrário, <c>false</c>.</returns>
    bool IsValidVariableClassCompiled(EPayrollVariableCode variableCode);
}
