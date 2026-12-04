using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FluentValidation;
using NCalc;

namespace Payroll.Engine.Domain.Entities;

/// <summary>
/// Entidade de Domínio Rica que centraliza os metadados, a matriz de incidências fiscais e a gramática 
/// sintática de uma Rubrica da folha de pagamento.
/// NOTA DE ARQUITETURA (DDD): Protege a integridade do identificador único ('EventCode') na instanciação 
/// e atua como a fonte oficial de parametrization para o enriquecimento dos holerites em memória.
/// O uso de 'nameof()' sobre este enum elimina magic strings na resolução 
/// de parâmetros do NCalc e garante segurança em tempo de compilação.
/// </summary>
/// <remarks>
/// Construtor de Domínio: Garante a padronização e higienização (caixa alta) do identificador único desde a instanciação.
/// </remarks>
public class PayrollEvent(string eventCode)
{
    /// <summary>
    /// Código identificador único da rubrica (Ex: PR001, DE015, IN001). Imutável externamente após a criação.
    /// </summary>    
    public string EventCode { get; private set; } = eventCode?.ToUpperInvariant() ?? string.Empty;

    /// <summary>
    /// Descrição nominal da rubrica exibida no demonstrativo de pagamento (holerite) e relatórios fiscais.
    /// </summary>         
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Classificação contábil da rubrica (Provento, Desconto, Informativo ou Informativo Dedutor).
    /// </summary>                
    public EEventType EventType { get; set; }

    /// <summary>
    /// Estratégia de resolução matemática do evento (Fórmula dinâmica via MathEval/NCalc, Classe Compilada ou Valor Fixo).
    /// </summary>    
    public ECalculationType CalculationType { get; set; }

    /// <summary>
    /// Unidade de medida associada ao indexador de base do evento (Valor, Hora, Dia ou Unidade).
    /// </summary>    
    public ECalculationBase CalculationBase { get; set; }

    /// <summary>
    /// Expressão matemática ou lógica avaliada em tempo de execução pelo interpretador NCalc (quando aplicável).
    /// </summary>    
    public string Formula { get; set; } = string.Empty; 

    /// <summary>
    /// Indica se o valor apurado nesta rubrica compõe a base de cálculo da Previdência Social (IN001 - INSS).
    /// </summary>    
    public bool HasINSS { get; set; } 

    /// <summary>
    /// Indica se o valor apurado nesta rubrica compõe a base de rendimentos tributáveis do Imposto de Renda (IN002 - IRRF).
    /// </summary>
    public bool HasIRRF { get; set; } 

    /// <summary>
    /// Indica se o valor apurado nesta rubrica compõe a base de recolhimento do Fundo de Garantia (IN003 - FGTS).
    /// </summary>
    public bool HasFGTS { get; set; } 

    /// <summary>
    /// Indica se esta rubrica atua como um evento acumulador de base de cálculo (Ex: IN001 - Base INSS, 
    /// IN002 - Base IRRF, IN003 - Base FGTS), diferenciando-a de outras rubricas puramente informativas (IN).
    /// NOTA DE NEGÓCIO: Orienta o motor sobre quais eventos agregam incidências fiscais no holerite.
    /// </summary>
    public bool IsIncidenceBase { get; set; }     

    /// <summary>
    /// Código do evento fiscal (Ex: 1000, 2000, 3000) utilizado para integração com sistemas de contabilidade e obrigações acessórias.
    /// </summary> 
    public string TaxEventCode { get; set; }     

    /// <summary>
    /// Construtor de Domínio: Garante a padronização e higienização (caixa alta) do identificador único desde a instanciação.
    /// </summary>
    public static EPayrollEventCode ParseEventCode(string eventCode)
    {
        if (string.IsNullOrWhiteSpace(eventCode) || 
            !Enum.TryParse<EPayrollEventCode>(eventCode, ignoreCase: true, out var eventEnum) || 
            !Enum.IsDefined(eventEnum))
        {
            throw new ArgumentException($"'{eventCode}': Event not found in {nameof(EPayrollEventCode)}!", nameof(eventCode));
        }

        return eventEnum;
    }    

    #region Database Configuration (EF Core Isolation)

    /// <summary>
    /// Encapsula as regras de mapeamento relacional (ORM) da entidade.
    /// NOTA DE ARQUITETURA: Manter a configuração aninhada elimina a poluição visual por 'Data Annotations' 
    /// nas propriedades puras do domínio, mantendo a coesão de alteração do esquema de dados no mesmo arquivo.
    /// </summary>
    public class PayrollEventDBConfiguration : IEntityTypeConfiguration<PayrollEvent>
    {
        private const int EventCodeLength = 5;
        private const int DescriptionMaximumLength = 50;
        private const int TaxEventCodeLength = 4;

        public void Configure(EntityTypeBuilder<PayrollEvent> modelbuilder)
        {
            modelbuilder.ToTable("PayrollEvents");

            modelbuilder.HasKey(p => p.EventCode);

            modelbuilder
                .Property(p => p.EventCode)
                .IsFixedLength(true)
                .HasMaxLength(EventCodeLength); 

            modelbuilder
                .Property(p => p.Description)
                .HasMaxLength(DescriptionMaximumLength)
                .IsRequired();

            modelbuilder
                .Property(p => p.Formula)
                .HasMaxLength(1023);

            modelbuilder
                .Property(p => p.TaxEventCode)
                .IsFixedLength(true)
                .HasMaxLength(TaxEventCodeLength);
        }
    }

    #endregion

    #region Business Grammar Validator (FluentValidation)

    /// <summary>
    /// Engine de validação de invariantes do modelo de negócio. 
    /// Protege o domínio contra corrupção de dados antes da persistência ou execução do motor matemático.
    /// </summary>
    public class PayrollEventValidator : AbstractValidator<PayrollEvent>
    {
        private const int EventCodeLength = 5;
        private const int DescriptionMaximumLength = 50;
        private const int TaxEventCodeLength = 4;

        public PayrollEventValidator()
        {
            RuleFor(x => x.EventCode) 
                .NotEmpty()
                .Length(EventCodeLength)
                .WithMessage($"Event Code (Payroll) must be exactly {EventCodeLength} characters.")
                .Must(ValidatorEventCode)
                .WithMessage("Event Code (Payroll) invalid.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description (Payroll) is required.")
                .MaximumLength(DescriptionMaximumLength)
                .WithMessage($"Description must not exceed {DescriptionMaximumLength} characters.");

            RuleFor(x => x.EventType)
                .IsInEnum()
                .WithMessage("Event Type (Payroll) is invalid.");

            RuleFor(x => x.CalculationType)
                .IsInEnum()
                .WithMessage("Calculation Type (Payroll) is invalid.");

            RuleFor(x => x.CalculationBase)
                .IsInEnum()
                .WithMessage("Calculation Base (Payroll) is invalid.");

            When(x => x.CalculationType == ECalculationType.ClassCompiled, () =>
            {
                RuleFor(x => x.Formula)
                    .Empty()
                    .WithMessage("Formula MUST NOT BE typed for calculation type compiled class.");
            }).Otherwise(() =>
            {
                RuleFor(x => x.Formula)
                    .NotEmpty()
                    .WithMessage("Formula MUST BE typed for the specified calculation type.")
                    .Must(ValidatorFormula)
                    .WithMessage("Mathematical formula is invalid.");
            });

            RuleFor(x => x.TaxEventCode)
                .Length(TaxEventCodeLength)
                .When(x => !string.IsNullOrEmpty(x.TaxEventCode))
                .WithMessage($"Tax Event Code (Payroll) must be exactly {TaxEventCodeLength} characters.");
        }

        /// <summary>
        ///  Validador do código do evento de folha de pagamento contra a lista oficial de eventos válidos (Enum EPayrollEventCode).
        /// </summary>
        /// <param name="eventCode"></param>
        /// <returns></returns>
        private bool ValidatorEventCode(string eventCode)
        {
            return UtilsPayroll.IsPayrollEvent(eventCode);
        }

        /// <summary>
        /// Validação Preventiva de Runtime: Submete a string da fórmula ao AST (Abstract Syntax Tree) 
        /// do NCalc antes de salvar no banco de dados, blindando o motor de cálculos contra erros de sintaxe digitados pelo usuário.
        /// </summary>
        private bool ValidatorFormula(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula)) 
            {
                return false;
            }

            try
            {
                var expressionMathEval = new Expression(formula);
                return !expressionMathEval.HasErrors();
            }
            catch
            {
                return false;
            }
        }
    }

    #endregion
}
