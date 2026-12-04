using Payroll.Engine.Domain.Dtos;

namespace Payroll.Engine.Application.Interfaces;

/// Contrato de Orquestração Principal do Motor de Cálculo de Folha de Pagamento.
/// Definido na camada de Aplicação para garantir a Inversão de Dependência (DIP).
/// NOTA DE ARQUITETURA (Dependency Inversion Principle - SOLID): Define a porta de entrada (Port) 
/// para a camada de Aplicação e APIs dispararem o processamento em lote de holerites, desacoplando 
/// os consumidores da implementação concreta do motor e facilitando a criação de mocks em testes unitários.
/// </summary>
public interface IPayrollCalculator
{
    /// <summary>
    /// Executa o pipeline completo de processamento da folha para todos os colaboradores e contratos carregados, 
    /// resolvendo fórmulas dinâmicas, classes especialistas compiladas e bases de incidência fiscal.
    /// </summary>
    /// <returns>A coleção consolidada de <see cref="EmployeePaySlipDto"/> com os valores e referências devidamente liquidados.</returns>
    List<EmployeePaySlipDto> Calculate();
}