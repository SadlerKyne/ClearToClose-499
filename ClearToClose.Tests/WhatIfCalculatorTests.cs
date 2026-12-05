using ClearToClose.Services;

namespace ClearToClose.Tests;

public class WhatIfCalculatorTests
{
    [Fact]
    public void PayingOffADebt_LowersDti()
    {
        // 2000 of payments on 5000 income is 40% (Close). Paying off a 300 loan gives 34% (Ready).
        var percent = WhatIfCalculator.Percent(5000m, 2000m, [300m], 0m);
        Assert.Equal(34.0m, percent);
        Assert.Equal("Ready", DtiCalculator.Status(percent));
    }

    [Fact]
    public void AddingANewPayment_RaisesDti()
    {
        // A new 450 car payment takes 1500 (30%) to 1950 (39%).
        var percent = WhatIfCalculator.Percent(5000m, 1500m, [], 450m);
        Assert.Equal(39.0m, percent);
        Assert.Equal("Close", DtiCalculator.Status(percent));
    }

    [Fact]
    public void PayOffAndNewPayment_WorkTogether()
    {
        Assert.Equal(1250m, WhatIfCalculator.DebtPayments(1500m, [400m, 100m], 250m));
    }

    [Fact]
    public void NegativeNewPayment_IsIgnored()
    {
        Assert.Equal(1500m, WhatIfCalculator.DebtPayments(1500m, [], -200m));
    }

    [Fact]
    public void Payments_NeverGoBelowZero()
    {
        Assert.Equal(0m, WhatIfCalculator.DebtPayments(100m, [400m], 0m));
    }

    [Fact]
    public void NoIncome_GivesNoPercent()
    {
        Assert.Null(WhatIfCalculator.Percent(0m, 500m, [], 0m));
    }
}
