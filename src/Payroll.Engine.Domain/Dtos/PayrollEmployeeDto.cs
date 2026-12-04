namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO de granularidade fina contendo o cadastro e o perfil contratual ativo do Trabalhador.
/// NOTA DE ARQUITETURA: Estrutura enxuta desenhada para alta performance no Heap de memória,
/// transportando exclusivamente as variáveis biométricas e financeiras necessárias para a injeção de parâmetros 
/// no motor de fórmulas dinâmicas.
/// </summary>
public class PayrollEmployeeDto
{  
    public int EnterpriseId { get; set; }

    /// <summary>
    /// Identificador do vínculo empregatício. Essencial para o isolamento de cálculos
    /// em cenários de múltiplos contratos ou transferências de filiais.
    /// </summary>
    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// Valor bruto base para os cálculos de proventos e médias.
    /// Tipado como 'decimal' para garantir precisão aritmética estrita exigida em auditorias fiscais.
    /// </summary>
    public decimal BaseSalary { get; set; }

    /// <summary>
    /// A jornada contratual regulamentar mensal do funcionário (ex: 220h, 180h).
    /// Atua como denominador padrão no cálculo do salário-hora.
    /// </summary>
    public decimal ContractualHours { get; set; }

    /// <summary>
    /// Determina a unidade de medida do salário base (Mensalista, Horista ou Diarista).
    /// Altera a estratégia matemática de cálculo de faltas, descontos semanais remunerados (DSR) e horas extras.
    /// </summary>
    public ESalaryType SalaryType { get; set; }
}
