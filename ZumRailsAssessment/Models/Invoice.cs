namespace ZumRailsAssessment.Models;

/// <summary>
/// Represents an invoice in the system.
/// </summary>
public class Invoice
{
    public string InvoiceId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public string? PaidByPaymentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}

/// <summary>
/// Invoice status enumeration.
/// </summary>
public enum InvoiceStatus
{
    Unpaid,
    Paid,
    Cancelled
}
