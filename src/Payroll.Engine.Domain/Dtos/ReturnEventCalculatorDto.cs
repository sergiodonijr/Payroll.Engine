namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO de retorno padronizado e unificado para o processamento individual de qualquer rubrica da folha.
/// NOTA DE ARQUITETURA: Atua como contrato único de saída tanto para o motor de fórmulas dinâmicas (MathEval/NCalc) 
/// quanto para as classes especialistas compiladas (Strategy Pattern).
/// </summary>
public class ReturnEventCalculatorDto
{
    /// <summary>
    /// Indexador quantitativo final apurado ou preservado para a rubrica (Ex: 30,00 dias, 10,00 horas, 14,00% de alíquota).
    /// </summary>
    public decimal Reference { get; set; }

    /// <summary>
    /// Resultado financeiro monetário final liquidado para o evento no holerite.
    /// </summary>
    public decimal Value { get; set; }    

    /// <summary>
    /// Define se a classe especialista ou o motor MathEval conseguiu processar e resolver com sucesso a rubrica correspondente.
    /// </summary>
    public bool IsProcessed { get; set; }
}