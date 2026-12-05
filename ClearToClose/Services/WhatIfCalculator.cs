namespace ClearToClose.Services;

// What-If math: the user's DTI if they paid off some debts and/or took on
// a new monthly payment. Nothing here is saved.
public static class WhatIfCalculator
{
    // Monthly debt payments after removing paid-off debts and adding a new payment.
    public static decimal DebtPayments(decimal currentPayments, IEnumerable<decimal> paidOffPayments, decimal newPayment)
    {
        var payments = currentPayments - paidOffPayments.Sum() + Math.Max(newPayment, 0m);
        return Math.Max(payments, 0m);
    }

    // The DTI percent for the What-If, or null when there is no income.
    public static decimal? Percent(decimal income, decimal currentPayments, IEnumerable<decimal> paidOffPayments, decimal newPayment) =>
        DtiCalculator.Percent(DebtPayments(currentPayments, paidOffPayments, newPayment), income);
}
