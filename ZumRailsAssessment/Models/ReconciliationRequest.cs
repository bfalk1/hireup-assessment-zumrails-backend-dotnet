namespace ZumRailsAssessment.Models;

/// <summary>
/// Request model for reconciling a payment to an invoice.
/// </summary>
public class ReconciliationRequest
{
    /// <summary>
    /// The payment ID to reconcile.
    /// </summary>
    public string PaymentId { get; set; } = string.Empty;
    
    /// <summary>
    /// The invoice ID to reconcile the payment to.
    /// </summary>
    public string InvoiceId { get; set; } = string.Empty;
    
    /// <summary>
    /// Expected amount for validation. Must match both payment and invoice amounts.
    /// </summary>
    public decimal Amount { get; set; }
}
