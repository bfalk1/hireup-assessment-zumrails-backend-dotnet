namespace ZumRailsAssessment.Models;

/// <summary>
/// Represents a payment in the system.
/// </summary>
public class Payment
{
    public string PaymentId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? InvoiceId { get; set; }
    public bool IsReconciled { get; set; }
    public DateTime? ReconciledAt { get; set; }
}
