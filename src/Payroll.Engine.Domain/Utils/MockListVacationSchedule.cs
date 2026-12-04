namespace Payroll.Engine.Domain.Utils;

/// <summary>
/// Repositório em memória (Mock) da programação de férias dos colaboradores para a PoC.
/// </summary>
public class MockListVacationSchedule
{
    private static List<VacationScheduleDto>? _listVacationSchedule;

    public static List<VacationScheduleDto> ListVacationSchedule => _listVacationSchedule ??= Load();

    /// <summary>
    /// Carrega a lista de programação de férias dos colaboradores para a PoC.
    /// </summary>
    /// <returns></returns>
    private static List<VacationScheduleDto> Load()
    {
        return
        [
            new VacationScheduleDto
            {
                Id = 1,
                EmployeeId = 1,
                StartDate = new DateTime(2026, 11, 9),
                FinishDate = new DateTime(2026, 11, 28),
                LeaveDay = 20,
                LeftDay = 10,
                BonusDay = 0
            },
            new VacationScheduleDto
            {
                Id = 2,
                EmployeeId = 2,
                StartDate = new DateTime(2026, 12, 7),
                FinishDate = new DateTime(2026, 12, 21),
                LeaveDay = 15,
                LeftDay = 15,
                BonusDay = 0
            }
        ];        
    }
    
    public static IQueryable<VacationScheduleDto> LoadVacationSchedule()
    {
        return ListVacationSchedule.AsQueryable();
    }

    /// <summary>
    /// Busca a programação de férias ativa do colaborador na competência (Mês/Ano) informada.
    /// Retorna <c>null</c> caso não exista programação agendada para o período.
    /// </summary>
    public static VacationScheduleDto? GetDataVacationSchedule(int employeeId, DateTime referenceDate)
    {
        return ListVacationSchedule.FirstOrDefault(w => 
            w.EmployeeId == employeeId &&
            w.StartDate.Month == referenceDate.Month && 
            w.StartDate.Year == referenceDate.Year);
    }
}
