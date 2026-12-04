namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO de retorno padronizado para o processamento de encargos sociais e tributos progressivos (INSS, IRRF).
/// NOTA DE ARQUITETURA: Encapsula de forma coesa e fortemente tipada (decimal puro) os três pilares 
/// exigidos para a composição e auditoria fiscal do holerite (alíquota aplicada, valor retido e parcela deduzida), 
/// eliminando retornos múltiplos desestruturados ou tuplas anônimas.
/// </summary>
public class ReturnTaxCalculationDto
{
    /// <summary>
    /// Alíquota nominal ou efetiva enquadrada na faixa da tabela tributária (Ex: 7.50%, 14.00%, 27.50%).
    /// Alimenta diretamente o campo de 'Referência' da rubrica no demonstrativo de pagamento.
    /// </summary>
    public decimal TaxReference { get; set; }

    /// <summary>
    /// Valor monetário líquido final apurado para desconto ou retenção tributária.
    /// Já submetido ao arredondamento contábil estrito de duas casas decimais.
    /// </summary>
    public decimal TaxValue { get; set; }        

    /// <summary>
    /// Valor da parcela a deduzir aplicada no cálculo (utilizado principalmente na tabela do IRRF 
    /// para suavização da transição entre faixas ou registro de deduções legais).
    /// </summary>
    public decimal TaxDeduction { get; set; }    
}