namespace Payroll.Engine.Infrastructure.Evaluation;

public class PayrollCalculator(
    PayrollEnterpriseDto enterprise, 
    List<PayrollEmployeeDto> listEmployee, 
    List<EmployeePaySlipDto> listPaySlip) : IPayrollCalculator
{
    private readonly PayrollEnterpriseDto _enterprise = enterprise ?? throw new ArgumentNullException(nameof(enterprise));
    private readonly List<PayrollEmployeeDto> _listEmployee = listEmployee ?? throw new ArgumentNullException(nameof(listEmployee));  
    private readonly List<EmployeePaySlipDto> _listPaySlip = listPaySlip ?? throw new ArgumentNullException(nameof(listPaySlip));

    /// <summary>
    /// Calcula a folha de pagamento para todos os colaboradores da empresa, processando os eventos de cada colaborador e gerando os respectivos holerites.
    /// </summary>
    /// <returns>Lista de holerites calculados.</returns>
    public List<EmployeePaySlipDto> Calculate()
    {        
        Console.WriteLine("=== STARTING PAYROLL CALCULATION PIPELINE ===");
        List<EmployeePaySlipDto> calculatedPaySlips = [];

        // Agrupa os holerites por Empresa e Empregado para busca O(1)
        var paySlipsLookup = _listPaySlip
            .ToLookup(p => new { p.EnterpriseId, p.EmployeeId });

        // Indexa os eventos da empresa em Dicionário para enriquecimento O(1)
        var enterpriseEventsMap = _enterprise.ListPayrollEvent
            .ToDictionary(k => k.EventCode);

        foreach (var employee in _listEmployee)
        {
            // Materializa a coleção do empregado uma única vez na memória
            var currentPaySlips = paySlipsLookup[new { employee.EnterpriseId, employee.EmployeeId }]
                .ToList();

            // Hidrata os metadados corporativos e a matriz de incidências fiscais em tempo O(1)
            UpdateDataEmployeePaySlip(currentPaySlips);

            // Garante a precedência contábil obrigatória (PR -> DE -> IN -> ID) antes do cálculo
            currentPaySlips = UtilsPayroll
                .OrderPayrollEventByEventType(currentPaySlips, p => p.EventCode);            

            // Instancia o contexto compartilhado de memória do holerite para resolução de dependências
            PayrollCalculationDataDto payrollCalculationDataDto = new()
            {
                Enterprise = _enterprise,
                Employee = employee,                
                ListEmployeePaySlip = currentPaySlips
            };

            // Pipeline sequencial de liquidação das rubricas do colaborador
            foreach (var paySlip in currentPaySlips)
            {
                paySlip.EventReference = HelperPayrollCalculation.ToConversionHourAndDecimal(
                        _enterprise,
                        paySlip.EventCode,
                        paySlip.EventReference,
                        EPayrollConversionHourAndDecimal.HourToDecimal);

                payrollCalculationDataDto.EmployeePaySlip = paySlip;

                // Delega o cálculo ao roteador polimórfico (Fórmula dinâmica vs. Classe Compilada vs. Valor Fixo)
                var returnEventCalculated = new EventCalculator(paySlip.EventCode, paySlip, payrollCalculationDataDto)
                    .Calculate();

                // Atualiza o estado financeiro diretamente na referência da lista em memória
                paySlip.EventReference = HelperPayrollCalculation.ToConversionHourAndDecimal(
                        _enterprise,
                        paySlip.EventCode,
                        returnEventCalculated.Reference,
                        EPayrollConversionHourAndDecimal.DecimalToHour);

                paySlip.EventValue = returnEventCalculated.Value;
                paySlip.IsProcessed = returnEventCalculated.IsProcessed;

                calculatedPaySlips.Add(paySlip);                        
            }
            
        }

        Console.WriteLine("=== PAYROLL CALCULATION PIPELINE EXECUTED SUCCESSFULLY ===");

        return calculatedPaySlips;
    }

    /// <summary>
    /// Enriquece os lançamentos brutos do holerite do colaborador com os metadados oficiais 
    /// e a matriz de incidências fiscais configuradas na empresa (INSS, IRRF, FGTS).
    /// NOTA DE PERFORMANCE: Indexa o catálogo de eventos corporativos em um dicionário em memória 
    /// para garantir resolução em tempo constante O(1) antes de iniciar o pipeline de cálculo.
    /// </summary>
    /// <param name="employeePaySlips">Coleção de lançamentos do holerite do colaborador atual.</param>
    private void UpdateDataEmployeePaySlip(List<EmployeePaySlipDto> employeePaySlips)
    {
        var enterpriseEventsMap = _enterprise.ListPayrollEvent
            .ToDictionary(k => k.EventCode);

        foreach (var paySlip in employeePaySlips)
        {
            if (enterpriseEventsMap.TryGetValue(paySlip.EventCode, out var eventEnterprise))
            {
                paySlip.EventDescription = eventEnterprise.Description;
                paySlip.EventType = eventEnterprise.EventType;
                paySlip.HasINSS = eventEnterprise.HasINSS;
                paySlip.HasIRRF = eventEnterprise.HasIRRF;
                paySlip.HasFGTS = eventEnterprise.HasFGTS;
                paySlip.IsIncidenceBase = eventEnterprise.IsIncidenceBase;
                paySlip.IsProcessed = false;
            }
        }        
    }    
}
