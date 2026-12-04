namespace Payroll.Engine.Domain.Dtos;

/// <summary>
/// DTO que representa o agendamento e os saldos de dias de férias de um colaborador na competência.
/// </summary>
public class VacationScheduleDto
{
    public int Id { get; set; }

    /// <summary>Identificador único do colaborador detentor do período aquisitivo/gozo.</summary>
    public int EmployeeId { get; set; }

    /// <summary>Data de início do gozo das férias.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Data de término do gozo das férias.</summary>
    public DateTime FinishDate { get; set; }

    /// <summary>Quantidade de dias de gozo efetivo de férias na competência.</summary>
    public int LeaveDay { get; set; }

    /// <summary>Saldo remanescente de dias de férias após o período programado.</summary>
    public int LeftDay { get; set; }

    /// <summary>Quantidade de dias convertidos em abono pecuniário (venda de férias).</summary>
    public int BonusDay { get; set; }  

}
