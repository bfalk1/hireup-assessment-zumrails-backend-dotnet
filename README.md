# Technical Assessment: Senior Backend Developer (C#/.NET)

**Project:** The Payment Reconciliation Engine  
**Role:** Senior Backend Developer  
**Tech Stack:** C# (.NET 9), ASP.NET Core, xUnit  
**Focus:** Concurrency, Idempotency, Middleware Architecture, System Design

---

## Getting Started

Clone this repository:
```bash
git clone [REPO_URL]
cd zumrails-backend-assessment
```

See `SETUP.md` for detailed setup instructions.

---

## 1. Scenario & Context

You are a Senior Backend Engineer at ZumRails. We're scaling our payment processing platform and need a robust reconciliation system that matches incoming payments to invoices.

**The Problem:** We currently rely on a legacy payment system to track payment and invoice state. It's reliable but slow (~100ms latency per operation). We need a high-performance middleware layer that reconciles payments in real-time without duplicate processing.

**The "Ask" from Leadership:**
> "Build a robust reconciliation engine that matches payments to invoices. Each payment can only be reconciled once - if 10 identical requests arrive simultaneously, only ONE should process. This system must handle thousands of concurrent requests without duplicate reconciliations and must add less than 20ms of latency to the pipeline."

---

## 2. Technical Requirements

### A. The Middleware (The Gatekeeper)
Create an ASP.NET Core Middleware component (`ReconciliationMiddleware`).
- Intercept every reconciliation request
- If payment not yet reconciled: Process and mark as reconciled
- If payment already reconciled: Return `409 Conflict`
- Must be idempotent

### B. The Concurrency Challenge (Duplicate Processing)
**Scenario:** A webhook fires 10 times for the same payment (retry storm).

**Requirement:** Only ONE reconciliation should succeed. The other 9 must return `409 Conflict`.

**Constraint:** You cannot rely solely on the database for this check due to latency. You must implement a strategy to handle this in-memory first.

### C. Performance (The 20ms Limit)
The provided `LegacyPaymentRepository` has a simulated latency of 100ms. You must call this repository as minimally as possible while ensuring eventual consistency.

### D. Testing (Critical)
You must implement comprehensive unit tests:
- **Test 1:** `TryReconcile_ReturnsFalse_WhenAlreadyReconciled`
- **Test 2:** `ConcurrentReconciliations_OnlyOneSucceeds` (10 concurrent requests = 1 success, 9 conflicts)

---

## 3. Project Structure

```
ZumRailsAssessment/
├── Middleware/
│   └── ReconciliationMiddleware.cs    # TODO: Implement
├── Services/
│   ├── IReconciliationService.cs      # Interface provided
│   └── ReconciliationService.cs       # TODO: Implement
├── Repositories/
│   ├── ILegacyPaymentRepository.cs    # DO NOT MODIFY
│   └── LegacyPaymentRepository.cs     # DO NOT MODIFY
├── Models/
│   └── Payment.cs                     # Provided
├── Program.cs                         # Register services here
└── ZumRailsAssessment.csproj

ZumRailsAssessment.Tests/
├── ReconciliationServiceTests.cs      # TODO: Implement tests
└── ReconciliationMiddlewareTests.cs   # TODO: Implement tests
```

---

## 4. What You Need to Implement

### ReconciliationService (`Services/ReconciliationService.cs`)
**Status:** Currently throws `NotImplementedException`

**Task:** Implement `TryReconcileAsync(string paymentId, string invoiceId)`

**Requirements:**
- Cache reconciliation status to avoid 100ms database calls
- Atomic check-and-reconcile to prevent duplicates
- Return `true` if reconciled, `false` if already processed
- Must complete in < 20ms after cache warm-up

### ReconciliationMiddleware (`Middleware/ReconciliationMiddleware.cs`)
**Status:** Needs implementation

**Task:** Implement the middleware

**Requirements:**
- Extract `payment_id` from `X-Payment-Id` header
- Extract `invoice_id` from `X-Invoice-Id` header
- Call `ReconciliationService.TryReconcileAsync()`
- Return `409 Conflict` if already reconciled
- Allow request to proceed if reconciliation succeeded

### Tests (`ZumRailsAssessment.Tests/`)
**Status:** Test files with stubs provided

**Task:** Implement all test methods

---

## 5. Provided Code (DO NOT MODIFY)

### `LegacyPaymentRepository`
```csharp
// Simulates slow legacy payment system (100ms latency)
// DO NOT MODIFY

public interface ILegacyPaymentRepository
{
    Task<Payment?> GetPaymentAsync(string paymentId);
    Task<bool> MarkReconciledAsync(string paymentId, string invoiceId);
    Task<bool> IsReconciledAsync(string paymentId);
}
```

### Test Payments
- `PAY001`: $100, not reconciled
- `PAY002`: $250, not reconciled  
- `PAY003`: $500, already reconciled
- `PAY_CONCURRENT`: $1000, for concurrency testing

---

## 6. Success Criteria

- [ ] All tests implemented and passing (`dotnet test`)
- [ ] `TryReconcileAsync()` fully implemented
- [ ] Middleware returns 409 for already-reconciled payments
- [ ] Concurrency test passes: 10 requests = 1 success, 9 conflicts
- [ ] Response time < 20ms after cache warm-up
- [ ] Code is clean and well-organized

---

## 7. Testing

```bash
# Build
dotnet build

# Run tests
dotnet test

# Run API
cd ZumRailsAssessment && dotnet run

# Test endpoints
curl -H "X-Payment-Id: PAY001" -H "X-Invoice-Id: INV001" http://localhost:5000/api/reconcile
curl -H "X-Payment-Id: PAY003" -H "X-Invoice-Id: INV003" http://localhost:5000/api/reconcile  # Should return 409
```

---

Good luck! 🚀
