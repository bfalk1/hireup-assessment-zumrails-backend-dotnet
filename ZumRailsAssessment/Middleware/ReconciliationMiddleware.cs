using ZumRailsAssessment.Services;

namespace ZumRailsAssessment.Middleware;

/// <summary>
/// Middleware that enforces payment reconciliation idempotency.
/// 
/// Requirements:
/// - Extract payment_id from X-Payment-Id header
/// - Extract invoice_id from X-Invoice-Id header
/// - Call ReconciliationService.TryReconcileAsync()
/// - Return 409 Conflict if already reconciled
/// - Allow request to proceed if reconciliation succeeded
/// - Must add less than 20ms latency
/// </summary>
public class ReconciliationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ReconciliationMiddleware> _logger;

    public ReconciliationMiddleware(
        RequestDelegate next,
        ILogger<ReconciliationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IReconciliationService reconciliationService)
    {
        // TODO: Implement the middleware
        // - Extract payment_id from X-Payment-Id header
        // - Extract invoice_id from X-Invoice-Id header
        // - Return 400 if headers missing
        // - Call reconciliationService.TryReconcileAsync()
        // - Return 409 Conflict if already reconciled
        // - Call _next(context) if reconciliation succeeded
        
        await _next(context);
    }
}
