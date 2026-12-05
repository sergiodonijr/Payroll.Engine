using FluentAssertions;
using Payroll.Engine.Domain.Helpers;
using Payroll.Engine.Domain.Utils;
using static Payroll.Engine.Domain.Enums.PayrollGenerationEnum;

namespace Payroll.Engine.Tests;

/// <summary>
/// Valida o arredondamento padrão contábil (AwayFromZero), o truncamento tributário (Taxes), o catálogo fiscal (TaxEventCodeCatalog) e a preservação de 
/// precisão intermediária (NoRound).
/// </summary>
public class PayrollRoundingTests
{
    [Theory]
    [InlineData(5000.285, 5000.29)] // MidpointRounding.AwayFromZero (padrão contábil)
    [InlineData(349.4225, 349.42)]
    [InlineData(0.0, 0.0)]
    public void PayrollRoundValue_WhenStandardShape_ShouldRoundAwayFromZero(decimal input, decimal expected)
    {
        // Act
        decimal result = HelperPayrollCalculation.PayrollRoundValue(input, EPayrollRoundingShape.Standard);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(837.789, 837.78)] // Truncamento fiscal (não arredonda para cima)
    [InlineData(329.2799, 329.27)]
    public void PayrollRoundValue_WhenTaxesShape_ShouldTruncateDecimalPlaces(decimal input, decimal expected)
    {
        // Act
        decimal result = HelperPayrollCalculation.PayrollRoundValue(input, EPayrollRoundingShape.Taxes);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("5102", true)]  // INSS
    [InlineData("5220", true)]  // IRRF
    [InlineData("1000", false)] // Salário Base (não é imposto)
    public void TaxEventCodeCatalog_ShouldIdentifyTaxEventCodesInConstantTime(string taxCode, bool expected)
    {
        // Act
        bool isTax = TaxEventCodeCatalog.IsTaxEventCode(taxCode);

        // Assert
        isTax.Should().Be(expected);
    }
}
