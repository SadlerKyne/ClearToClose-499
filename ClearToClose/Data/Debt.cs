using System.ComponentModel.DataAnnotations;

namespace ClearToClose.Data;

// A debt the user is paying off, like a car loan or a credit card.
public class Debt
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must be 100 characters or less.")]
    public string Name { get; set; } = "";

    // What is still owed on the debt.
    [Range(typeof(decimal), "0", "100000000", ErrorMessage = "Balance can't be negative.")]
    public decimal Balance { get; set; }

    // The minimum monthly payment. This is the number that counts toward DTI.
    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Monthly payment must be greater than 0.")]
    public decimal MonthlyPayment { get; set; }

    // The Identity user who owns this debt. Every query filters on this.
    public string UserId { get; set; } = "";
}
