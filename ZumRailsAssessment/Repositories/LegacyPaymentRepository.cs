using ZumRailsAssessment.Models;

namespace ZumRailsAssessment.Repositories;

/// <summary>
/// Legacy payment repository that simulates a slow database.
/// This has a simulated latency of ~100ms per operation.
/// DO NOT call this directly on every request - you must implement caching!
/// 
/// IMPORTANT: The code in this class and ILegacyPaymentRepository should NOT be adjusted.
/// These classes are provided as-is and should be used as specified.
/// </summary>
public class LegacyPaymentRepository : ILegacyPaymentRepository
{
    // In-memory storage for simulation purposes
    // In a real scenario, this would be a database
    private readonly Dictionary<string, Payment> _payments = new()
    {
        { "PAY-001", new Payment { PaymentId = "PAY-001", Amount = 150.00m, Status = PaymentStatus.Pending, CreatedAt = DateTime.UtcNow.AddDays(-5) } },
        { "PAY-002", new Payment { PaymentId = "PAY-002", Amount = 200.00m, Status = PaymentStatus.Pending, CreatedAt = DateTime.UtcNow.AddDays(-4) } },
        { "PAY-003", new Payment { PaymentId = "PAY-003", Amount = 75.50m, Status = PaymentStatus.Pending, CreatedAt = DateTime.UtcNow.AddDays(-3) } },
        { "PAY-004", new Payment { PaymentId = "PAY-004", Amount = 500.00m, Status = PaymentStatus.Reconciled, ReconciledToInvoiceId = "INV-999", ReconciledAt = DateTime.UtcNow.AddDays(-1), CreatedAt = DateTime.UtcNow.AddDays(-10) } }
    };

    private readonly Dictionary<string, Invoice> _invoices = new()
    {
        { "INV-001", new Invoice { InvoiceId = "INV-001", Amount = 150.00m, Status = InvoiceStatus.Unpaid, CreatedAt = DateTime.UtcNow.AddDays(-6) } },
        { "INV-002", new Invoice { InvoiceId = "INV-002", Amount = 200.00m, Status = InvoiceStatus.Unpaid, CreatedAt = DateTime.UtcNow.AddDays(-5) } },
        { "INV-003", new Invoice { InvoiceId = "INV-003", Amount = 75.50m, Status = InvoiceStatus.Unpaid, CreatedAt = DateTime.UtcNow.AddDays(-4) } },
        { "INV-004", new Invoice { InvoiceId = "INV-004", Amount = 500.00m, Status = InvoiceStatus.Paid, PaidByPaymentId = "PAY-004", PaidAt = DateTime.UtcNow.AddDays(-1), CreatedAt = DateTime.UtcNow.AddDays(-11) } }
    };

    private readonly Dictionary<string, Reconciliation> _reconciliations = new();

    private readonly object _lock = new();

    public async Task<Payment?> GetPaymentAsync(string paymentId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            return _payments.TryGetValue(paymentId, out var payment) 
                ? ClonePayment(payment) 
                : null;
        }
    }

    public async Task<Invoice?> GetInvoiceAsync(string invoiceId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            return _invoices.TryGetValue(invoiceId, out var invoice) 
                ? CloneInvoice(invoice) 
                : null;
        }
    }

    public async Task<bool> MarkPaymentReconciledAsync(string paymentId, string invoiceId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            if (!_payments.TryGetValue(paymentId, out var payment))
            {
                return false;
            }

            if (payment.Status == PaymentStatus.Reconciled)
            {
                return false; // Already reconciled
            }

            payment.Status = PaymentStatus.Reconciled;
            payment.ReconciledToInvoiceId = invoiceId;
            payment.ReconciledAt = DateTime.UtcNow;
            return true;
        }
    }

    public async Task<bool> MarkInvoicePaidAsync(string invoiceId, string paymentId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            if (!_invoices.TryGetValue(invoiceId, out var invoice))
            {
                return false;
            }

            if (invoice.Status == InvoiceStatus.Paid)
            {
                return false; // Already paid
            }

            invoice.Status = InvoiceStatus.Paid;
            invoice.PaidByPaymentId = paymentId;
            invoice.PaidAt = DateTime.UtcNow;
            return true;
        }
    }

    public async Task<Reconciliation?> GetReconciliationAsync(string reconciliationId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            return _reconciliations.TryGetValue(reconciliationId, out var reconciliation) 
                ? CloneReconciliation(reconciliation) 
                : null;
        }
    }

    public async Task<Reconciliation?> GetReconciliationByPaymentIdAsync(string paymentId)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            var reconciliation = _reconciliations.Values
                .FirstOrDefault(r => r.PaymentId == paymentId);
            return reconciliation != null ? CloneReconciliation(reconciliation) : null;
        }
    }

    public async Task SaveReconciliationAsync(Reconciliation reconciliation)
    {
        // Simulate database latency
        await Task.Delay(100);

        lock (_lock)
        {
            _reconciliations[reconciliation.ReconciliationId] = CloneReconciliation(reconciliation);
        }
    }

    // Clone methods to prevent external modification of internal state
    private static Payment ClonePayment(Payment p) => new()
    {
        PaymentId = p.PaymentId,
        Amount = p.Amount,
        Status = p.Status,
        ReconciledToInvoiceId = p.ReconciledToInvoiceId,
        CreatedAt = p.CreatedAt,
        ReconciledAt = p.ReconciledAt
    };

    private static Invoice CloneInvoice(Invoice i) => new()
    {
        InvoiceId = i.InvoiceId,
        Amount = i.Amount,
        Status = i.Status,
        PaidByPaymentId = i.PaidByPaymentId,
        CreatedAt = i.CreatedAt,
        PaidAt = i.PaidAt
    };

    private static Reconciliation CloneReconciliation(Reconciliation r) => new()
    {
        ReconciliationId = r.ReconciliationId,
        PaymentId = r.PaymentId,
        InvoiceId = r.InvoiceId,
        Amount = r.Amount,
        ReconciledAt = r.ReconciledAt
    };
}
