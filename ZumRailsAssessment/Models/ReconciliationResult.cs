namespace ZumRailsAssessment.Models;

/// <summary>
/// Result of a reconciliation operation.
/// </summary>
public class ReconciliationResult
{
    /// <summary>
    /// Unique identifier for this reconciliation.
    /// </summary>
    public string ReconciliationId { get; set; } = string.Empty;
    
    /// <summary>
    /// The payment ID that was reconciled.
    /// </summary>
    public string PaymentId { get; set; } = string.Empty;
    
    /// <summary>
    /// The invoice ID the payment was reconciled to.
    /// </summary>
    public string InvoiceId { get; set; } = string.Empty;
    
    /// <summary>
    /// Status of the reconciliation operation.
    /// </summary>
    public ReconciliationStatus Status { get; set; }
    
    /// <summary>
    /// Human-readable message describing the result.
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// When the reconciliation was processed.
    /// </summary>
    public DateTime ProcessedAt { get; set; }
}

/// <summary>
/// Status of a reconciliation operation.
/// </summary>
public enum ReconciliationStatus
{
    /// <summary>
    /// Payment successfully reconciled to invoice.
    /// </summary>
    Reconciled,
    
    /// <summary>
    /// Payment was already reconciled (idempotent return).
    /// </summary>
    AlreadyReconciled,
    
    /// <summary>
    /// Payment not found in the system.
    /// </summary>
    PaymentNotFound,
    
    /// <summary>
    /// Invoice not found in the system.
    /// </summary>
    InvoiceNotFound,
    
    /// <summary>
    /// Payment and invoice amounts do not match.
    /// </summary>
    AmountMismatch,
    
    /// <summary>
    /// Invoice has already been paid by another payment.
    /// </summary>
    InvoiceAlreadyPaid,
    
    /// <summary>
    /// Reconciliation failed due to an error.
    /// </summary>
    Failed
}
