namespace ZumRailsAssessment.Models;

/// <summary>
/// Request model for batch reconciliation.
/// </summary>
public class BatchReconciliationRequest
{
    /// <summary>
    /// List of reconciliation requests to process.
    /// </summary>
    public List<ReconciliationRequest> Requests { get; set; } = new();
    
    /// <summary>
    /// Maximum number of concurrent reconciliations. Default is 5.
    /// </summary>
    public int MaxConcurrency { get; set; } = 5;
}
