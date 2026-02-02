namespace ZumRailsAssessment.Services;

/// <summary>
/// Service for handling payment reconciliation with idempotency and caching.
/// </summary>
public interface IReconciliationService
{
    /// <summary>
    /// Attempts to reconcile a payment with an invoice.
    /// This operation must be idempotent and handle concurrency.
    /// </summary>
    /// <param name="paymentId">The payment ID</param>
    /// <param name="invoiceId">The invoice ID to reconcile with</param>
    /// <returns>True if reconciliation succeeded, false if already reconciled</returns>
    Task<bool> TryReconcileAsync(string paymentId, string invoiceId);

    /// <summary>
    /// Checks if a payment is already reconciled.
    /// </summary>
    /// <param name="paymentId">The payment ID</param>
    /// <returns>True if reconciled, false otherwise</returns>
    Task<bool> IsReconciledAsync(string paymentId);
}
