namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

/// <summary>
/// Fábrica abstrata base projetada sob o Open-Closed Principle (OCP).
/// Centraliza o fluxo de orquestração interna e delega a criação e validação 
/// de instâncias de variáveis compiladas para as especializações herdeiras.
/// </summary>
/// <param name="variableCode">Código regulamentar da variável associado ao ciclo de vida da fábrica.</param>
/// <param name="payrollCalculationData">Contexto compartilhado em memória contendo os dados do colaborador, empresa e holerite.</param>
public abstract class BaseFactoryVariableClassCompiled(
    EPayrollVariableCode variableCode, 
    PayrollCalculationDataDto payrollCalculationData) : IBaseFactoryVariableClassCompiled
{
    /// <summary>
    /// Código da varíavel fortemente tipado associado à instância atual da fábrica.
    /// </summary>    
    protected readonly EPayrollVariableCode _variableCode = variableCode;
    protected readonly PayrollCalculationDataDto _payrollCalculationData = payrollCalculationData;

    /// <summary>
    /// Orquestra a resolução e o ciclo de vida da variável compilada. 
    /// Este método é selado logicamente contra alterações de código (Core Engine), 
    /// transferindo manutenções de catálogo puramente para as regras dos métodos abstratos.
    /// </summary>
    /// <returns>Uma instância válida que implementa <see cref="IVariableClassCompiled"/>.</returns>
    /// <exception cref="InvalidOperationException">Disparada caso o código da variável não possua um mapeamento de classe concreto correspondente.</exception>
    protected IVariableClassCompiled GetInstanceVariableClassCompiled()
    {
        if (IsValidVariableClassCompiled(_variableCode))
        {
            return CreaterInstanceVariableClassCompiled();
        }

        throw new InvalidOperationException($"No variable class is defined for variable code '{_variableCode}'.");    
    }

    /// <summary>
    /// Abstração fabril responsável por instanciar fisicamente a classe correspondente a variável (ex: new VarBaseSalary()).
    /// </summary>
    public abstract IVariableClassCompiled CreaterInstanceVariableClassCompiled();

    /// <summary>
    /// Valida de forma polimórfica se o código da variável informada possui suporte ativo nas definições de compilação do sistema.
    /// </summary>
     public abstract bool IsValidVariableClassCompiled(EPayrollVariableCode variableCode);    
}
