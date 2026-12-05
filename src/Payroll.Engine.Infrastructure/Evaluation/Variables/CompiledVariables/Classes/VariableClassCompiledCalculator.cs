namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

/// <summary>
/// Motor de execução estático (Execution Engine) especializado para variáveis nativas.
/// Garante a aplicação rígida do ciclo de vida computacional de qualquer classe que assine o contrato compilado.
/// </summary>
public class VariableClassCompiledCalculator
{
    /// <summary>
    /// Orquestra sequencialmente os ganchos de ciclo de vida de uma variável, 
    /// forçando a limpeza de registradores antes de disparar o cálculo da regra de negócio.
    /// </summary>
    /// <param name="variableClassCompiled">A instância polimórfica da variável a ser processada.</param>
    /// <returns>Um <see cref="ReturnVariableCalculatorDto"/> contendo o snapshot financeiro final e consolidado.</returns>
    /// <remarks>
    /// Este método atua como uma barreira arquitetural de Inversão de Controle (IoC), impedindo 
    /// que classes especialistas herdeiras retenham lógicas de estado sujas (Dirty States) entre loops de funcionários.
    /// </remarks>
    public static ReturnVariableCalculatorDto CalculatorClassCompiled(IVariableClassCompiled variableClassCompiled)
    {
        // 1. Aplica o Short-Circuit de segurança zerando propriedades ou buffers na Heap de memória
        variableClassCompiled.ResetPropertiesValue();

        // 2. Dispara a execução polimórfica da regra de cálculo estrita da variável
        return variableClassCompiled.Calculate();
    }
}