# Technical Assessment: Senior Backend Developer (C#/.NET)
### Project: The Payment Reconciliation Engine

**Role:** Senior Backend Developer  
**Tech Stack:** C# (.NET 9), ASP.NET Core, xUnit  
**Focus:** Concurrency, Idempotency, Batch Processing, System Design

---

## 1. Scenario & Context
You are a Senior Backend Engineer at ZumRails, a Montreal-based fintech company specializing in payment processing. We process thousands of payments daily and need a robust system to match incoming payments to their corresponding invoices.

**The Problem:** We rely on a legacy payment database to track payments and invoices. It is reliable but slow (~100ms latency per read/write). We need a **high-performance Payment Reconciliation Engine** that can process payments in real-time while ensuring data integrity.

**The "Ask" from Leadership:** > "Build a robust reconciliation engine that matches payments to invoices. Each payment can only be reconciled ONCE (idempotent). If 10 concurrent requests try to reconcile the same payment, only 1 should succeed. The system must also support batch processing for end-of-day reconciliation and must respond in under **20ms** for status queries."

---

## 2. Technical Requirements

### A. The Reconciliation Service (Core Logic)
* Create a `ReconciliationService` that handles payment-to-invoice matching.
* A payment can only be reconciled to **one** invoice (1:1 mapping).
* Once a payment is reconciled, subsequent reconciliation attempts must fail.
* The service must validate that payment and invoice amounts match.
* Return appropriate status: `Reconciled`, `AlreadyReconciled`, `PaymentNotFound`, `InvoiceNotFound`, `AmountMismatch`.

### B. The Idempotency Challenge (Critical)
* **Scenario:** A payment `PAY-001` is submitted for reconciliation. Due to network issues, the client retries and sends **10 parallel requests** simultaneously.
* **Requirement:** Only **ONE** request must succeed in reconciling the payment. The other 9 must return `AlreadyReconciled`.
* **Constraint:** You cannot rely solely on the database for this check due to the latency requirement. You must implement a strategy to handle this "Double-Reconciliation" problem efficiently (e.g., locking, atomic operations, or optimistic concurrency).

### C. Batch Processing (Concurrent Operations)
* Implement `BatchReconciliationService` to process multiple reconciliation requests concurrently.
* The batch processor should handle failures gracefully - one failed reconciliation should not stop the entire batch.
* Track individual results for each reconciliation in the batch.
* Implement configurable concurrency limits to prevent overwhelming the database.

### D. Performance (The 20ms Limit)
* The provided `LegacyPaymentRepository` has a simulated latency of **100ms**.
* You must call this repository as minimally as possible to satisfy the speed requirement.
* Implement caching for payment status queries - cached responses must return in < 20ms.

### E. Testing (Critical - You Must Implement Tests)
* **You are required to implement comprehensive unit tests** to verify your logic.
* **Test Case 1:** You must implement a test `ReconcilePayment_Succeeds_WhenPaymentAndInvoiceMatch` - Verify successful reconciliation.
* **Test Case 2:** You must implement a test `ReconcilePayment_ReturnsAlreadyReconciled_WhenPaymentPreviouslyReconciled` - Verify idempotency.
* **Test Case 3 (The Stress Test):** You must implement a test `ConcurrentReconciliation_OnlyOneSucceeds` - Verify that 10 concurrent requests for the same payment results in exactly **1 Success** and **9 AlreadyReconciled**.
* **Test Case 4:** You must implement tests for batch processing with mixed success/failure scenarios.
* Test class structures with basic setup are provided in `ZumRailsAssessment.Tests/`, but **you must implement all test methods yourself**.

---

## 3. Starter Code & Setup Instructions

### Project Structure
The solution is already set up with:
- **ZumRailsAssessment**: Main API project (.NET 9)
- **ZumRailsAssessment.Tests**: Test project with xUnit (.NET 9)
- **LegacyPaymentRepository**: Provided repository that simulates slow database (100ms latency)
  - **IMPORTANT:** The code in `ILegacyPaymentRepository` and `LegacyPaymentRepository` should NOT be adjusted. These classes are provided as-is.
  - Available methods: `GetPaymentAsync`, `GetInvoiceAsync`, `MarkPaymentReconciledAsync`, `MarkInvoicePaidAsync`, `GetReconciliationAsync`, `SaveReconciliationAsync`
- **ReconciliationService**: Service class that needs implementation
- **BatchReconciliationService**: Batch processing service that needs implementation
- **Test files**: Test class structures provided - **you must implement all test methods**

### Initial Setup
See [SETUP.md](SETUP.md) for detailed setup instructions. Quick start:

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests (you must implement tests first - no tests will run until you write them)
dotnet test
```

## 4. What You Need to Implement

### ReconciliationService (`ZumRailsAssessment/Services/ReconciliationService.cs`)
- **Status:** Currently throws `NotImplementedException`
- **Task:** Implement `ReconcileAsync(ReconciliationRequest request)` method
- **Requirements:**
  - Implement caching to avoid 100ms database calls for status queries
  - Add concurrency control (locking/atomic operations)
  - Ensure idempotency - only one successful reconciliation per payment
  - Return appropriate `ReconciliationResult` with status
  - Validate payment and invoice amounts match

### PaymentStatusService (`ZumRailsAssessment/Services/PaymentStatusService.cs`)
- **Status:** Currently throws `NotImplementedException`
- **Task:** Implement `GetPaymentStatusAsync(string paymentId)` method
- **Requirements:**
  - Cache payment status for < 20ms response time
  - Return current reconciliation status
  - Handle cache invalidation when reconciliation occurs

### BatchReconciliationService (`ZumRailsAssessment/Services/BatchReconciliationService.cs`)
- **Status:** Currently throws `NotImplementedException`
- **Task:** Implement `ProcessBatchAsync(BatchReconciliationRequest request)` method
- **Requirements:**
  - Process multiple reconciliation requests concurrently
  - Implement configurable concurrency limit (default: 5)
  - Track individual results for each item in the batch
  - Handle partial failures gracefully
  - Return aggregated results with success/failure counts

### ReconciliationController (`ZumRailsAssessment/Controllers/ReconciliationController.cs`)
- **Status:** Endpoints defined but need integration
- **Task:** Wire up endpoints to services
- **Endpoints:**
  - `POST /api/reconciliation/reconcile` - Single reconciliation
  - `POST /api/reconciliation/batch` - Batch reconciliation
  - `GET /api/reconciliation/payment/{paymentId}/status` - Get payment status
  - `GET /api/reconciliation/status/{reconciliationId}` - Get reconciliation details

### Tests (`ZumRailsAssessment.Tests/`)
- **Status:** Test class structures with basic setup provided - **you must implement all test methods**
- **Task:** **Implement comprehensive unit tests** for all components
- **Requirements:**
  - **You must implement** `ReconcilePayment_Succeeds_WhenPaymentAndInvoiceMatch` test
  - **You must implement** `ReconcilePayment_ReturnsAlreadyReconciled_WhenPaymentPreviouslyReconciled` test
  - **You must implement** `ConcurrentReconciliation_OnlyOneSucceeds` test for idempotency
  - **You must implement** batch processing tests
  - **You must implement** payment status caching tests
  - **You must ensure** all tests pass

---

## 5. Data Models

### Payment
```csharp
public class Payment
{
    public string PaymentId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } // Pending, Reconciled, Failed
    public string? ReconciledToInvoiceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReconciledAt { get; set; }
}
```

### Invoice
```csharp
public class Invoice
{
    public string InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; } // Unpaid, Paid, Cancelled
    public string? PaidByPaymentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
```

### ReconciliationRequest
```csharp
public class ReconciliationRequest
{
    public string PaymentId { get; set; }
    public string InvoiceId { get; set; }
    public decimal Amount { get; set; } // Expected amount (for validation)
}
```

### ReconciliationResult
```csharp
public class ReconciliationResult
{
    public string ReconciliationId { get; set; }
    public ReconciliationStatus Status { get; set; }
    public string Message { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public enum ReconciliationStatus
{
    Reconciled,           // Success
    AlreadyReconciled,    // Payment was already reconciled (idempotent return)
    PaymentNotFound,
    InvoiceNotFound,
    AmountMismatch,
    InvoiceAlreadyPaid,
    Failed
}
```

---

## 6. Success Criteria

Your implementation is complete when:
1. **All tests are implemented and passing** (`dotnet test` shows all tests passing)
2. `ReconciliationService.ReconcileAsync()` is fully implemented with idempotency
3. Payment status queries return in < 20ms (caching implemented)
4. Concurrent reconciliation test passes: 10 requests = 1 success, 9 already-reconciled
5. Batch processing works with configurable concurrency limits
6. API endpoints are functional and return appropriate responses
7. Error handling is robust - failures are handled gracefully

## 7. Testing

**Important:** Testing is a mandatory part of this assessment. You must implement unit tests for all components.

### Run Tests
```bash
dotnet test
```

**Note:** You must implement tests before running `dotnet test` - no tests will execute until you write them.

### Test the API
1. Start the API: `cd ZumRailsAssessment && dotnet run`
2. Test with `X-Client-Id` header using curl:
   ```bash
   # Reconcile a payment
   curl -X POST http://localhost:5000/api/reconciliation/reconcile \
     -H "X-Client-Id: client1" \
     -H "Content-Type: application/json" \
     -d '{"paymentId": "PAY-001", "invoiceId": "INV-001", "amount": 150.00}'
   
   # Check payment status (should be fast - cached)
   curl -H "X-Client-Id: client1" http://localhost:5000/api/reconciliation/payment/PAY-001/status
   ```

### Test Data
- `PAY-001`: $150.00 (pending)
- `PAY-002`: $200.00 (pending)
- `PAY-003`: $75.50 (pending)
- `PAY-004`: $500.00 (already reconciled)
- `INV-001`: $150.00 (unpaid)
- `INV-002`: $200.00 (unpaid)
- `INV-003`: $75.50 (unpaid)
- `INV-004`: $500.00 (paid)

## 8. Implementation Approach

### Core Requirements (Must Implement)
You must implement the following core components:
- **ReconciliationService**: Implement `ReconcileAsync()` method
- **PaymentStatusService**: Implement `GetPaymentStatusAsync()` method with caching
- **BatchReconciliationService**: Implement `ProcessBatchAsync()` method
- **Tests**: **You must implement** unit tests in all test files

### File Organization
**You are free to organize your code structure as you see fit.** This is part of the assessment - we want to see how you structure a solution. Consider:
- Separation of concerns
- Test organization
- Dependency injection setup
- Code organization patterns

**Important Notes:**
- **You are free to add helper methods, helper classes, and modify existing code** where you feel appropriate.
- **Exception:** The code in `ILegacyPaymentRepository` and `LegacyPaymentRepository` should NOT be adjusted. These classes are provided as-is and must be used as specified.

---

## 9. Evaluation Criteria

We will evaluate your solution based on:

1. **Correctness** (30%): Does the solution work as specified? Do all tests pass?
2. **Concurrency Handling** (25%): Is idempotency properly implemented? Are race conditions handled?
3. **Performance** (20%): Does the caching work? Are status queries < 20ms?
4. **Code Quality** (15%): Is the code clean, readable, and well-organized?
5. **Testing** (10%): Are tests comprehensive and well-written?

Good luck! 🚀
