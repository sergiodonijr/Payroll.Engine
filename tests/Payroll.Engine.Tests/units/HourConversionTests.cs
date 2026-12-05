using FluentAssertions;
using Payroll.Engine.Domain.Extensions;

namespace Payroll.Engine.Tests;

/// <summary>
/// Valida a conversão bidirecional entre horas relógio (sexagesimal) e horas centesimais (decimais), incluindo o tratamento de virada de 60 minutos e o 
/// bloqueio para minutos inválidos (>= 60).
/// </summary>
public class HourConversionTests
{
    [Theory]
    [InlineData(10.15, 10.25)] // 10h15min -> 10,25h
    [InlineData(5.30, 5.50)]   // 05h30min -> 05,50h
    [InlineData(0.0, 0.0)]
    public void HourToDecimal_WhenValidSexagesimalHours_ShouldConvertAccurately(decimal sexagesimal, decimal expectedDecimal)
    {
        // Act
        decimal result = sexagesimal.HourToDecimal();

        // Assert
        result.Should().Be(expectedDecimal);
    }

    [Theory]
    [InlineData(10.25, 10.15)] // 10,25h -> 10h15min
    [InlineData(5.50, 5.30)]   // 05,50h -> 05h30min
    [InlineData(10.995, 11.00)] // Virada de 60 minutos arredondada para próxima hora cheia
    public void DecimalToHour_WhenValidDecimalHours_ShouldConvertToClockFormat(decimal decimalHours, decimal expectedSexagesimal)
    {
        // Act
        decimal result = decimalHours.DecimalToHour();

        // Assert
        result.Should().Be(expectedSexagesimal);
    }

    [Fact]
    public void HourToDecimal_WhenMinutesEqualOrGreaterThan60_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        decimal invalidHour = 10.65m;

        // Act
        Action act = () => invalidHour.HourToDecimal();

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
