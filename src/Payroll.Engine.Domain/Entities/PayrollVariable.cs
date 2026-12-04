using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FluentValidation;

namespace Payroll.Engine.Domain.Entities;

// <summary>
/// Inicializa uma nova instância de <see cref="PayrollVariable"/> preservando a capitalização original (PascalCase) 
/// do código identificador para compatibilidade estrita com o parser do NCalc e o Enum <see cref="EPayrollVariableCode"/>.
/// </summary>
/// <param name="variableCode">Identificador textual da variável cadastrada na empresa.</param> 
public class PayrollVariable(string variableCode)
{
    /// <summary>
    /// Inicializa uma nova instância de <see cref="PayrollVariable"/> normalizando o código identificador.
    public string VariableCode { get; private set; } = variableCode ?? string.Empty;

    /// <summary>
    /// Descrição nominal da variável exibida no demonstrativo de pagamento (holerite) e relatórios fiscais.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Converte de forma segura e performática uma string de código da variável para o Enum forte correspondente.
    /// </summary>
    public static EPayrollVariableCode ParseVariableCode(string variableCode)
    {
        if (string.IsNullOrWhiteSpace(variableCode) || 
            !Enum.TryParse<EPayrollVariableCode>(variableCode, ignoreCase: true, out var variableEnum) || 
            !Enum.IsDefined(variableEnum))
        {
            throw new ArgumentException($"'{variableCode}': Variable not found in {nameof(EPayrollVariableCode)}!", nameof(variableCode));
        }

        return variableEnum;
    }

    #region Database Configuration (EF Core Isolation)

    /// <summary>
    /// Configuração estrita de persistência para <see cref="PayrollVariable"/>.
    /// Implementa o padrão de isolamento por mapeamento explícito (Clean Architecture).
    /// </summary>
    public class PayrollVariableDBConfiguration : IEntityTypeConfiguration<PayrollVariable>
    {
        private const int VariableCodeLength = 30;
        private const int DescriptionMaximumLength = 50;

        public void Configure(EntityTypeBuilder<PayrollVariable> modelbuilder)
        {
            modelbuilder.ToTable("PayrollVariables");

            modelbuilder.HasKey(p => p.VariableCode);

            modelbuilder
                .Property(p => p.VariableCode)
                .HasMaxLength(VariableCodeLength); 

            modelbuilder
                .Property(p => p.Description)
                .HasMaxLength(DescriptionMaximumLength)
                .IsRequired();
        }
    }

    #endregion


    #region Business Grammar Validator (FluentValidation)

    /// <summary>
    /// Validador de invariantes de negócio para a entidade <see cref="PayrollVariable"/>.
    /// </summary>
    public class PayrollVariableValidator : AbstractValidator<PayrollVariable>
    {
        private const int VariableCodeLength = 30;
        private const int DescriptionMaximumLength = 50;

        public PayrollVariableValidator()
        {
            RuleFor(x => x.VariableCode) 
                .NotEmpty()
                .Length(VariableCodeLength)
                .WithMessage($"Variable Code (Payroll) must be exactly {VariableCodeLength} characters.")
                .Must(ValidatorVariableCode)
                .WithMessage("Variable Code (Payroll) invalid.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description (Payroll) is required.")
                .MaximumLength(DescriptionMaximumLength)
                .WithMessage($"Description must not exceed {DescriptionMaximumLength} characters.");
        }

        private bool ValidatorVariableCode(string variableCode)
        {
            return UtilsPayroll.IsPayrollVariable(variableCode);
        }       
    }

    #endregion
}
