namespace Payroll.Engine.Domain.Utils;

public static class DataLoad
{
    private static readonly DateTime _paymentDate = new(2026, 11, 5);
    private static readonly DateTime _referenceDate = new(2026, 11, 1);

    // 1. SEED DA EMPRESA (Enterprise DTO)
    public static PayrollEnterpriseDto DefaultDataPayrollEnterpriseDto()
    {   
        /// <summary>
        /// Inicializa uma instância de <see cref="PayrollEnterpriseDto"/> com dados simulados para fins de teste e benchmark do motor de eventos.
        /// </summary>
        return new PayrollEnterpriseDto()
        {
            EnterpriseId = 1,
            UsesAccountingMonth = true, // 30 Dias padrão comercial
            GeneralAdvanceRate = 40m,
            PayrollGenerationMode = EPayrollGenerationMode.Monthly,
            PaymentDate = _paymentDate,
            CalculationBaseHourlyDisplayInHour = true,
            FgtsDepositRate = 0.08m,

            ListPayrollEvent =
            [
                new (nameof(EPayrollEventCode.PR001)) 
                {
                    Description = "Salary Base", 
                    EventType = EEventType.Earning, 
                    CalculationType = ECalculationType.ClassCompiled, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "",
                    HasINSS = true,
                    HasIRRF = true,
                    HasFGTS = true,
                    IsIncidenceBase = false,
                    TaxEventCode = "1000"
                },
                new (nameof(EPayrollEventCode.PR002)) 
                {
                    Description = "Overtime 50%", 
                    EventType = EEventType.Earning, 
                    CalculationType = ECalculationType.Formula, 
                    CalculationBase = ECalculationBase.Hour, 
                    Formula = $"({nameof(EPayrollVariableCode.VarBaseSalary)} / {nameof(EPayrollVariableCode.VarContractualHours)}) * 1.5", 
                    HasINSS = true,
                    HasIRRF = true,
                    HasFGTS = true,
                    IsIncidenceBase = false,
                    TaxEventCode = "1001"
                },
                new (nameof(EPayrollEventCode.PR003)) 
                {
                    Description = "Overtime 75%", 
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.Formula, 
                    CalculationBase = ECalculationBase.Hour, 
                    Formula = $"({nameof(EPayrollVariableCode.VarBaseSalary)} / {nameof(EPayrollVariableCode.VarContractualHours)}) * 1.75", 
                    HasINSS = true,
                    HasIRRF = true,
                    HasFGTS = true,                    
                    IsIncidenceBase = false,
                    TaxEventCode = "1001"
                },
                new (nameof(EPayrollEventCode.PR020)) 
                {
                    Description = "Allowance", 
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.NoFormula, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = true,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "2010"
                },
                new (nameof(EPayrollEventCode.PR030)) 
                {
                    Description = "Vacation", 
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.ClassCompiled, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = true,
                    HasIRRF = false,
                    HasFGTS = true,
                    IsIncidenceBase = false,
                    TaxEventCode = "1000"
                },
                new (nameof(EPayrollEventCode.PR031)) 
                {
                    Description = "Vacation OneThird", 
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.Formula, 
                    CalculationBase = ECalculationBase.Value,
                    Formula = $"{nameof(EPayrollEventCode.PR030)} / {ConstantsPayroll.NumberThree}", 
                    HasINSS = true,
                    HasIRRF = false,
                    HasFGTS = true,
                    IsIncidenceBase = false,
                    TaxEventCode = "1001"
                },
                new (nameof(EPayrollEventCode.PR050)) 
                {
                    Description = "Extra Bonus", 
                    EventType = EEventType.Earning,
                    CalculationType = ECalculationType.Formula, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = $"(if({nameof(EPayrollEventCode.PR001)}R <> 0, {nameof(EPayrollVariableCode.VarCurrentSalary)} / {nameof(EPayrollEventCode.PR001)}R , 0)) *  {nameof(EPayrollVariableCode.VarReportedReference)}", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "1006"
                },                                                
                new (nameof(EPayrollEventCode.DE001)) 
                {
                    Description = "Absences Deduction", 
                    EventType = EEventType.Deduction,
                    CalculationType = ECalculationType.Formula, 
                    CalculationBase = ECalculationBase.Day,
                    Formula = $"({nameof(EPayrollVariableCode.VarCurrentSalary)} / {nameof(EPayrollVariableCode.VarStandardDaysInMonth)})", 
                    HasINSS = true,
                    HasIRRF = true,
                    HasFGTS = false,                        
                    IsIncidenceBase = false,
                    TaxEventCode = "3040"
                },
                new (nameof(EPayrollEventCode.DE015)) 
                {
                    Description = "INSS", 
                    EventType = EEventType.Deduction,
                    CalculationType = ECalculationType.ClassCompiled, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                        
                    IsIncidenceBase = false,
                    TaxEventCode = "5102"
                },                
                new (nameof(EPayrollEventCode.DE018)) 
                {
                    Description = "IRRF", 
                    EventType = EEventType.Deduction,
                    CalculationType = ECalculationType.ClassCompiled, 
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "5220"
                },
                new (nameof(EPayrollEventCode.IN001)) 
                {
                    Description = "INSS Base", 
                    EventType = EEventType.Informative, 
                    CalculationType = ECalculationType.ClassCompiled,
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = true,
                    TaxEventCode = "8006"
                },
                new (nameof(EPayrollEventCode.IN002)) 
                {
                    Description = "IRRF Base", 
                    EventType = EEventType.Informative, 
                    CalculationType = ECalculationType.ClassCompiled,
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = true,
                    TaxEventCode = "8007"
                },
                new (nameof(EPayrollEventCode.IN003)) 
                {
                    Description = "FGTS Base", 
                    EventType = EEventType.Informative, 
                    CalculationType = ECalculationType.ClassCompiled,
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = true,
                    TaxEventCode = "8008"
                },
                new (nameof(EPayrollEventCode.IN020)) 
                {
                    Description = "Test: No Incidence Base", 
                    EventType = EEventType.Informative, 
                    CalculationType = ECalculationType.NoFormula,
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "8008"
                },                
                new (nameof(EPayrollEventCode.ID001)) 
                {
                    Description = "Test: Failure PayrollCalculation", 
                    EventType = EEventType.InformativeDeductive, 
                    CalculationType = 0,
                    CalculationBase = ECalculationBase.Value, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "0000"
                },
                new (nameof(EPayrollEventCode.ID002)) 
                {
                    Description = "Test: Heath Care", 
                    EventType = EEventType.InformativeDeductive, 
                    CalculationType = ECalculationType.NoFormula,
                    CalculationBase = ECalculationBase.Unit, 
                    Formula = "", 
                    HasINSS = false,
                    HasIRRF = false,
                    HasFGTS = false,                      
                    IsIncidenceBase = false,
                    TaxEventCode = "0000"
                }
            ],

            ListPayrollVariable =
            [
                new (nameof(EPayrollVariableCode.VarBaseSalary)) 
                { 
                    Description = "Base Salary" 
                },
                new (nameof(EPayrollVariableCode.VarCurrentSalary)) 
                { 
                    Description = "Current Salary" 
                },                
                new (nameof(EPayrollVariableCode.VarContractualHours)) 
                {
                    Description = "Contractual Hours"
                },
                new (nameof(EPayrollVariableCode.VarReportedValue)) 
                {
                    Description = "Reported Value"
                },
                new (nameof(EPayrollVariableCode.VarReportedReference)) 
                {
                    Description = "Reported Reference"
                },                
                new (nameof(EPayrollVariableCode.VarStandardDaysInMonth)) 
                {
                    Description = "Standard Days in Month"
                },
            ]
        };        
    }
 
     // 2. SEED DOS EMPREGADOS (Employee DTOs)
    public static List<PayrollEmployeeDto> DefaultDataListPayrollEmployeeDto()
    {
        return new List<PayrollEmployeeDto>()
        {
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                BaseSalary = 5000.29m, 
                ContractualHours = 220m, 
                SalaryType = ESalaryType.Monthly
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                BaseSalary = 50.64m, 
                ContractualHours = 200m, 
                SalaryType = ESalaryType.Hourly
            }
        };
    }  

    // 3. SEED DOS EVENTOS DO HOLERITE (PaySlip DTOs)
    public static List<EmployeePaySlipDto> DefaultDataListEmployeePaySlipDto()
    {
        return new List<EmployeePaySlipDto>()
        {
            // Holerite do Empregado 1 (Mensalista)
            new () 
            {
                EnterpriseId = 1,
                EmployeeId = 1,
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR001), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR002), 
                EventReference = 10.15m, 
                EventValue = 0m, 
                IsReferenceChanged = true,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR020), 
                EventReference = 1m, 
                EventValue = 800m, 
                IsReferenceChanged = true,
                IsValueChanged = true,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR030), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR031), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR050), 
                EventReference = 2m, 
                EventValue = 0m, 
                IsReferenceChanged = true,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.DE001), 
                EventReference = 3m, 
                EventValue = 151.92m, 
                IsReferenceChanged = true,
                IsValueChanged = true,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.DE015), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },             
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.DE018), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN001), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            }, 
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN002), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 1, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN003), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            },                        

            // Holerite do Empregado 2 (Horista)
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR001), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.PR003), 
                EventReference = 5.30m, 
                EventValue = 0m, 
                IsReferenceChanged = true,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.DE015), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },            
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.DE018), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN001), 
                EventReference = 0m, 
                EventValue = 0m, 
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN002), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN003), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.IN020), 
                EventReference = 0m, 
                EventValue = 15.85m,
                IsReferenceChanged = true,
                IsValueChanged = true,
            },            
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.ID001), 
                EventReference = 0m, 
                EventValue = 0m,
                IsReferenceChanged = false,
                IsValueChanged = false,
            },
            new () 
            {
                EnterpriseId = 1, 
                EmployeeId = 2, 
                ReferenceDate = _referenceDate, 
                PayrollGenerationMode = EPayrollGenerationMode.Monthly, 
                EventCode = nameof(EPayrollEventCode.ID002), 
                EventReference = 1m, 
                EventValue = 526.67m,
                IsReferenceChanged = true,
                IsValueChanged = true,
            },     
        };
    }
}
