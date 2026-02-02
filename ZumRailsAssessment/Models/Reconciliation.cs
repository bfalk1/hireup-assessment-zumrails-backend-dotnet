namespace ZumRailsAssessment.Models;

/// <summary>
/// Represents a completed reconciliation record.
/// </summary>
public class Reconciliation
{
    /// <summary>
    /// Unique identifier for this reconciliation.
    /// </summary>
    public string ReconciliationId { get; set; } = string.Empty;
    
    /// <summary>
    /// The payment that was reconciled.
    /// </summary>
    public string PaymentId { get; set; } = string.Empty;
    
    /// <summary>
    /// The invoice the payment was reconciled to.
    /// </summary>
    public string InvoiceId { get; set; } = string.Empty;
    
    /// <summary>
    /// The reconciled amount.
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// When the reconciliation occurred.
    /// </summary>
    public DateTime ReconciledAt { get; set; }
}
