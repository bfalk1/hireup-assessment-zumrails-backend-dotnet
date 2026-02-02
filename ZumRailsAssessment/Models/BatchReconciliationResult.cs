namespace ZumRailsAssessment.Models;

/// <summary>
/// Result of a batch reconciliation operation.
/// </summary>
public class BatchReconciliationResult
{
    /// <summary>
    /// Unique identifier for this batch.
    /// </summary>
    public string BatchId { get; set; } = string.Empty;
    
    /// <summary>
    /// Total number of reconciliation requests in the batch.
    /// </summary>
    public int TotalCount { get; set; }
    
    /// <summary>
    /// Number of successful reconciliations.
    /// </summary>
    public int SuccessCount { get; set; }
    
    /// <summary>
    /// Number of failed reconciliations.
    /// </summary>
    public int FailureCount { get; set; }
    
    /// <summary>
    /// Individual results for each reconciliation request.
    /// </summary>
    public List<ReconciliationResult> Results { get; set; } = new();
    
    /// <summary>
    /// When the batch processing started.
    /// </summary>
    public DateTime StartedAt { get; set; }
    
    /// <summary>
    /// When the batch processing completed.
    /// </summary>
    public DateTime CompletedAt { get; set; }
    
    /// <summary>
    /// Total processing time in milliseconds.
    /// </summary>
    public long ProcessingTimeMs { get; set; }
}
