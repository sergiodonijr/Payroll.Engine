namespace Payroll.Engine.Infrastructure.Reports.interfaces;

/// <summary>
/// Interface para geração e impressão de relatórios de folha de pagamento, especificamente contracheques.
/// </summary>
public interface IReportPaySlip
{
    /// <summary>
    /// Imprime os resultados do relatório de contracheques no console.
    /// </summary>
    void PrintResults();
};
