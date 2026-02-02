using ZumRailsAssessment.Models;

namespace ZumRailsAssessment.Repositories;

/// <summary>
/// Interface for the legacy payment repository.
/// This repository simulates a slow database with ~100ms latency per operation.
/// 
/// IMPORTANT: The code in this interface and LegacyPaymentRepository should NOT be adjusted.
/// These classes are provided as-is and should be used as specified.
/// </summary>
public interface ILegacyPaymentRepository
{
    /// <summary>
    /// Gets a payment by ID.
    /// Simulated latency: ~100ms
    /// </summary>
    Task<Payment?> GetPaymentAsync(string paymentId);

    /// <summary>
    /// Gets an invoice by ID.
    /// Simulated latency: ~100ms
    /// </summary>
    Task<Invoice?> GetInvoiceAsync(string invoiceId);

    /// <summary>
    /// Marks a payment as reconciled to a specific invoice.
    /// Simulated latency: ~100ms
    /// </summary>
    /// <returns>True if successful, false if payment was already reconciled</returns>
    Task<bool> MarkPaymentReconciledAsync(string paymentId, string invoiceId);

    /// <summary>
    /// Marks an invoice as paid by a specific payment.
    /// Simulated latency: ~100ms
    /// </summary>
    /// <returns>True if successful, false if invoice was already paid</returns>
    Task<bool> MarkInvoicePaidAsync(string invoiceId, string paymentId);

    /// <summary>
    /// Gets a reconciliation record by ID.
    /// Simulated latency: ~100ms
    /// </summary>
    Task<Reconciliation?> GetReconciliationAsync(string reconciliationId);

    /// <summary>
    /// Gets a reconciliation record by payment ID.
    /// Simulated latency: ~100ms
    /// </summary>
    Task<Reconciliation?> GetReconciliationByPaymentIdAsync(string paymentId);

    /// <summary>
    /// Saves a new reconciliation record.
    /// Simulated latency: ~100ms
    /// </summary>
    Task SaveReconciliationAsync(Reconciliation reconciliation);
}
