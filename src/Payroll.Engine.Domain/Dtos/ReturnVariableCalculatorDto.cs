namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO de retorno padronizado e unificado para o processamento individual de qualquer variável da folha.
/// NOTA DE ARQUITETURA: Atua como contrato único de saída tanto para o motor de fórmulas dinâmicas (MathEval/NCalc) 
/// quanto para as classes especialistas compiladas (Strategy Pattern). 
/// </summary>
public class ReturnVariableCalculatorDto
{
    /// <summary>
    /// Resultado financeiro monetário final liquidado para a variável.
    /// Tipado estritamente como 'decimal' não-nulável para assegurar precisão aritmética contábil.
    /// </summary>
    public decimal Value { get; set; }    
}