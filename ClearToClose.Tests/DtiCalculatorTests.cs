using ClearToClose.Services;

namespace ClearToClose.Tests;

public class DtiCalculatorTests
{
    [Fact]
    public void Percent_DividesDebtPaymentsByIncome()
    {
        Assert.Equal(10.0m, DtiCalculator.Percent(500m, 5000m));
    }

    [Fact]
    public void Percent_RoundsToOneDecimal()
    {
        // 1000 / 3000 = 33.333...%
        Assert.Equal(33.3m, DtiCalculator.Percent(1000m, 3000m));
    }

    [Fact]
    public void Percent_IsZeroWithNoDebts()
    {
        Assert.Equal(0m, DtiCalculator.Percent(0m, 5000m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Percent_IsNullWithNoIncome(decimal income)
    {
        Assert.Null(DtiCalculator.Percent(500m, income));
    }

    [Theory]
    [InlineData(0, "Ready")]
    [InlineData(36, "Ready")]
    [InlineData(36.1, "Close")]
    [InlineData(43, "Close")]
    [InlineData(43.1, "Not Yet")]
    [InlineData(80, "Not Yet")]
    public void Status_UsesTheReadyAndCloseLimits(decimal percent, string expected)
    {
        Assert.Equal(expected, DtiCalculator.Status(percent));
    }

    [Fact]
    public void Status_SaysNoIncomeWhenPercentIsNull()
    {
        Assert.Equal("No income yet", DtiCalculator.Status(null));
    }

    [Theory]
    [InlineData(20, "dti-ready")]
    [InlineData(40, "dti-close")]
    [InlineData(50, "dti-not-yet")]
    public void StatusClass_MatchesStatus(decimal percent, string expected)
    {
        Assert.Equal(expected, DtiCalculator.StatusClass(percent));
    }

    [Fact]
    public void StatusClass_IsNoneWithNoIncome()
    {
        Assert.Equal("dti-none", DtiCalculator.StatusClass(null));
    }
}
