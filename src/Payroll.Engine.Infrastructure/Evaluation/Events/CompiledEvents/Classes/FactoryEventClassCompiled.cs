namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

/// <summary>
/// Implementação concreta e especializada do catálogo fabril de rubricas corporativas.
/// Centraliza o mapeamento lógico e a instanciação física das classes de cálculo compiladas.
/// </summary>
/// <param name="eventCode">Código fortemente tipado do evento a ser gerenciado.</param>
public class FactoryEventClassCompiled(EPayrollEventCode eventCode, PayrollCalculationDataDto payrollCalculationData) 
    : BaseFactoryEventClassCompiled(eventCode, payrollCalculationData)
{
    /// <summary>
    /// Instancia fisicamente e isoladamente a classe especialista correspondente ao código mapeado.
    /// </summary>
    /// <returns>Uma nova instância que atende ao contrato de <see cref="IEventClassCompiled"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Disparada caso o código possua validação sintática positiva, mas falte o mapeamento físico correspondente.</exception>
    public override IEventClassCompiled CreaterInstanceEventClassCompiled()
    {
        //TODO: IEventClassCompiled eventClassCompiled;

        switch (_eventCode)
        {
            // Stub temporário de desenvolvimento: Utiliza a infraestrutura de PR001Event para validação 
            // estrutural do pipeline de dados enquanto as regras de desconto do IRRF não são injetadas.   
            #region Earnings  
            case EPayrollEventCode.PR001:
                //TODO: eventClassCompiled = new PR001Event(_eventCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollEventCode.PR030:
                //TODO: eventClassCompiled = new PR030Event(_eventCode.ToString(), _payrollCalculationData);                
                break;                
            #endregion    
            
            #region Deduction
            case EPayrollEventCode.DE015:
                //TODO: eventClassCompiled = new DE015Event(_eventCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollEventCode.DE018:              
                //TODO: eventClassCompiled = new DE018Event(_eventCode.ToString(), _payrollCalculationData);                
                break;

            #endregion  

            #region Informative
            case EPayrollEventCode.IN001:
                //TODO: eventClassCompiled = new IN001Event(_eventCode.ToString(), _payrollCalculationData);                
                break;  
            case EPayrollEventCode.IN002:
                //TODO: eventClassCompiled = new IN002Event(_eventCode.ToString(), _payrollCalculationData);                
                break;  
            case EPayrollEventCode.IN003:
                //TODO: eventClassCompiled = new IN003Event(_eventCode.ToString(), _payrollCalculationData);                
                break;                                                
            #endregion  

            #region InformativeDeduction
            #endregion  

            default:
                throw new ArgumentOutOfRangeException(nameof(_eventCode), _eventCode, "Unsupported payroll event code.");
        }

        //TODO:  return eventClassCompiled;
        return null;
    }

    /// <summary>
    /// Define de forma declarativa o escopo e o catálogo de códigos de eventos que possuem suporte a classes compiladas ativas na PoC.
    /// </summary>
    /// <param name="eventCode">Código sob análise léxica.</param>
    /// <returns><c>true</c> se a rubrica pertencer ao catálogo regulamentar; caso contrário, <c>false</c>.</returns>   
    public override bool IsValidEventClassCompiled(EPayrollEventCode eventCode)
    {
         // Catálogo declarado centralizado por categorias de folha
        bool isValidEvent = new[]
        {
            #region Earnings
            EPayrollEventCode.PR001,
            EPayrollEventCode.PR030,
            EPayrollEventCode.PR031,
            #endregion

            #region Deduction
            EPayrollEventCode.DE015,
            EPayrollEventCode.DE018,
            #endregion

            #region Informative
            EPayrollEventCode.IN001,
            EPayrollEventCode.IN002,
            EPayrollEventCode.IN003,
            #endregion

            #region InformativeDeduction
            #endregion
        }
        .Contains(eventCode);

        return isValidEvent;
    }    
}
