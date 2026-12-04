namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Repositório em memória (Mock/Stub) que simula as tabelas progressivas oficiais do Imposto de Renda (IRRF) por vigência.
/// NOTA DE ARQUITETURA: Isola a carga de alíquotas e parcelas a deduzir para execução determinística dos testes e 
/// benchmarks da PoC, eliminando dependências externas de I/O durante o desenvolvimento do motor de cálculo.
/// </summary>
public class MockListIRRF
{
    private static List<IrrfTaxDto> _listIrrfTax;

    /// <summary>
    /// Singleton em memória com inicialização tardia (Lazy Loading) das tabelas do Imposto de Renda.
    /// </summary>
    public static List<IrrfTaxDto> ListIrrfTax => _listIrrfTax ??= Load();

    /// <summary>
    /// Carrega os cenários históricos (2025 e 2026) com suas respectivas faixas salariais, alíquotas e parcelas a deduzir.
    /// </summary>
    private static List<IrrfTaxDto> Load()
    {
        return
        [
            new IrrfTaxDto
            {
                Id = 1,
                StartDate = new DateTime(2025, 1, 1),
                FinishDate = new DateTime(2025, 12, 31),
                DependentDiscount = 189.59m,
                DeductionLimit = 10,
                ListIrrfTaxRange =
                [
                    new IrrfTaxRangeDto { Id = 1, IrrfTaxId = 1, StartValue = 0m, FinishValue = 1200m, Tax = 0m, Deduction = 0m },
                    new IrrfTaxRangeDto { Id = 2, IrrfTaxId = 1, StartValue = 1200.01m, FinishValue = 2800.61m, Tax = 0.075m, Deduction = 142.8m },
                    new IrrfTaxRangeDto { Id = 3, IrrfTaxId = 1, StartValue = 2800.62m, FinishValue = 3780.05m, Tax = 0.15m, Deduction = 354.8m },
                    new IrrfTaxRangeDto { Id = 4, IrrfTaxId = 1, StartValue = 3780.06m, FinishValue = 4900.68m, Tax = 0.225m, Deduction = 636.13m },
                    new IrrfTaxRangeDto { Id = 5, IrrfTaxId = 1, StartValue = 4900.69m, FinishValue = 99999.99m, Tax = 0.275m, Deduction = 869.36m }
                ]
            },
            new IrrfTaxDto
            {
                Id = 2,
                StartDate = new DateTime(2026, 1, 1),
                FinishDate = null,
                DependentDiscount = 189.59m,
                DeductionLimit = 10,
                ListIrrfTaxRange =
                [
                    new IrrfTaxRangeDto { Id = 1, IrrfTaxId = 2, StartValue = 0m, FinishValue = 2112m, Tax = 0m, Deduction = 0m },
                    new IrrfTaxRangeDto { Id = 2, IrrfTaxId = 2, StartValue = 2112.01m, FinishValue = 2826.65m, Tax = 0.075m, Deduction = 158.4m },
                    new IrrfTaxRangeDto { Id = 3, IrrfTaxId = 2, StartValue = 2826.66m, FinishValue = 3751.05m, Tax = 0.15m, Deduction = 370.4m },
                    new IrrfTaxRangeDto { Id = 4, IrrfTaxId = 2, StartValue = 3751.06m, FinishValue = 4664.68m, Tax = 0.225m, Deduction = 651.73m },
                    new IrrfTaxRangeDto { Id = 5, IrrfTaxId = 2, StartValue = 4664.69m, FinishValue = 99999.99m, Tax = 0.275m, Deduction = 884.96m }
                ]
            }
        ];        
    }
    
    /// <summary>
    /// Expõe a coleção de tabelas como IQueryable para simular consultas de repositórios ORM (EF Core).
    /// </summary>
    public static IQueryable<IrrfTaxDto> LoadIRRF()
    {
        return ListIrrfTax.AsQueryable();
    }

    /// <summary>
    /// Localiza a tabela do Imposto de Renda vigente na data de pagamento informada (Regime de Caixa).
    /// NOTA DE RESILIÊNCIA: Retorna uma instância vazia (Null Object Pattern simplificado) caso nenhuma tabela 
    /// seja encontrada no período, prevenindo exceções de referência nula no motor de cálculo.
    /// </summary>
    public static IrrfTaxDto GetDataIRRF(DateTime referenceDate)
    {
        return ListIrrfTax.FirstOrDefault(w => 
            w.StartDate <= referenceDate && 
            (w.FinishDate >= referenceDate || w.FinishDate is null)) 
            ?? new IrrfTaxDto();
    }    
}
