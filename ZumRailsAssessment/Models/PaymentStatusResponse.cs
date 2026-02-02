namespace ZumRailsAssessment.Models;

/// <summary>
/// Response model for payment status queries.
/// </summary>
public class PaymentStatusResponse
{
    /// <summary>
    /// The payment ID.
    /// </summary>
    public string PaymentId { get; set; } = string.Empty;
    
    /// <summary>
    /// Current status of the payment.
    /// </summary>
    public PaymentStatus Status { get; set; }
    
    /// <summary>
    /// The invoice this payment was reconciled to, if any.
    /// </summary>
    public string? ReconciledToInvoiceId { get; set; }
    
    /// <summary>
    /// When the payment was reconciled, if applicable.
    /// </summary>
    public DateTime? ReconciledAt { get; set; }
    
    /// <summary>
    /// The payment amount.
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Whether this response was served from cache.
    /// </summary>
    public bool FromCache { get; set; }
}
