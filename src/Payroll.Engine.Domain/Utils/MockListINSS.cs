namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Repositório em memória (Mock/Stub) que simula as tabelas progressivas oficiais do INSS por vigência.
/// NOTA DE ARQUITETURA: Isola a carga de tabelas fiscais para execução determinística dos testes e benchmarks da PoC, 
/// eliminando dependências externas de I/O durante o desenvolvimento do motor de cálculo.
/// </summary>
public class MockListINSS
{
    private static List<InssTaxDto> _listInssTax;

    /// <summary>
    /// Singleton em memória com inicialização tardia (Lazy Loading) das tabelas previdenciárias.
    /// </summary>
    public static List<InssTaxDto> ListInssTax => _listInssTax ??= Load();

    /// <summary>
    /// Carrega os cenários históricos (2025 e 2026) com suas respectivas faixas salariais e alíquotas.
    /// </summary>
    private static List<InssTaxDto> Load()
    {
        return
        [
            new InssTaxDto
            {
                Id = 1,
                StartDate = new DateTime(2025, 1, 1),
                FinishDate = new DateTime(2025, 12, 31),
                MinimumSalary = 1420m,
                ListInssTaxRange =
                [
                    new InssTaxRangeDto { Id = 1, InssTaxId = 1, StartValue = 0m, FinishValue = 1200m, Tax = 0m },
                    new InssTaxRangeDto { Id = 2, InssTaxId = 1, StartValue = 1200.01m, FinishValue = 2500.61m, Tax = 0.075m },
                    new InssTaxRangeDto { Id = 3, InssTaxId = 1, StartValue = 2500.62m, FinishValue = 3700.05m, Tax = 0.09m },
                    new InssTaxRangeDto { Id = 4, InssTaxId = 1, StartValue = 3700.06m, FinishValue = 7900.68m, Tax = 0.14m }
                ]
            },
            new InssTaxDto
            {
                Id = 2,
                StartDate = new DateTime(2026, 1, 1),
                FinishDate = new DateTime(2026, 12, 31),
                MinimumSalary = 1518m,
                ListInssTaxRange =
                [
                    new InssTaxRangeDto { Id = 1, InssTaxId = 2, StartValue = 0m, FinishValue = 1518m, Tax = 0m },
                    new InssTaxRangeDto { Id = 2, InssTaxId = 2, StartValue = 1518.01m, FinishValue = 2793.88m, Tax = 0.09m },
                    new InssTaxRangeDto { Id = 3, InssTaxId = 2, StartValue = 2793.89m, FinishValue = 4190.83m, Tax = 0.12m },
                    new InssTaxRangeDto { Id = 4, InssTaxId = 2, StartValue = 4190.84m, FinishValue = 8157.41m, Tax = 0.14m }
                ]
            }
        ];        
    }
    
    /// <summary>
    /// Expõe a coleção de tabelas como IQueryable para simular consultas de repositórios ORM (EF Core).
    /// </summary>
    public static IQueryable<InssTaxDto> LoadINSS()
    {
        return ListInssTax.AsQueryable();
    }

    /// <summary>
    /// Localiza a tabela previdenciária vigente na data de referência informada.
    /// NOTA DE RESILIÊNCIA: Retorna uma instância vazia (Null Object Pattern simplificado) caso nenhuma tabela 
    /// seja encontrada no período, prevenindo exceções de referência nula no motor de cálculo.
    /// </summary>
    public static InssTaxDto GetDataINSS(DateTime referenceDate)
    {
        return ListInssTax.FirstOrDefault(w => 
            w.StartDate <= referenceDate && 
            (w.FinishDate >= referenceDate || w.FinishDate is null)) 
            ?? new InssTaxDto();
    }
}
