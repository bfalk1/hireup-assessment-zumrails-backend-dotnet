# Setup Guide

## Prerequisites

Install .NET SDK 9.0 or later:

**macOS (Homebrew):**
```bash
brew install dotnet
```

**Windows:**
Download from: https://dotnet.microsoft.com/download

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update && sudo apt-get install -y dotnet-sdk-9.0
```

Verify installation:
```bash
dotnet --version
```

## Initial Setup

1. **Navigate to the project directory:**
   ```bash
   cd <your-project-directory>
   ```
   (Replace `<your-project-directory>` with the path where you cloned or extracted the project)

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the solution:**
   ```bash
   dotnet build
   ```

## Running the Backend

Start the API server:

```bash
cd ZumRailsAssessment
dotnet run
```

You should see:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
      Now listening on: https://localhost:5001
```

The API is now running! 🚀

## Testing the API

The API requires the `X-Client-Id` header to identify which client is making the request. Since Swagger UI doesn't support adding custom headers by default, we recommend using `curl` or browser developer tools for testing.

### Testing with curl (Recommended)

```bash
# Reconcile a payment
curl -X POST http://localhost:5000/api/reconciliation/reconcile \
  -H "X-Client-Id: client1" \
  -H "Content-Type: application/json" \
  -d '{"paymentId": "PAY-001", "invoiceId": "INV-001", "amount": 150.00}'

# Get payment status
curl -H "X-Client-Id: client1" http://localhost:5000/api/reconciliation/payment/PAY-001/status

# Get reconciliation status
curl -H "X-Client-Id: client1" http://localhost:5000/api/reconciliation/status/REC-001

# Process batch reconciliation
curl -X POST http://localhost:5000/api/reconciliation/batch \
  -H "X-Client-Id: client1" \
  -H "Content-Type: application/json" \
  -d '{"requests": [{"paymentId": "PAY-002", "invoiceId": "INV-002", "amount": 200.00}]}'
```

### Testing with Browser Developer Tools

You can also test using your browser's developer tools:

1. Open your browser's Developer Tools (F12 or right-click → Inspect)
2. Go to the **Network** tab
3. Navigate to http://localhost:5000/swagger to view the API documentation
4. To make a request with headers, use the **Console** tab and run:
   ```javascript
   fetch('http://localhost:5000/api/reconciliation/payment/PAY-001/status', {
     headers: { 'X-Client-Id': 'client1' }
   }).then(r => r.json()).then(console.log)
   ```

### Viewing API Documentation with Swagger

You can view the API documentation at:

- **http://localhost:5000/swagger** ✅

### Test Data

The system includes these test payments:
- `PAY-001`: $150.00 (pending, not yet reconciled)
- `PAY-002`: $200.00 (pending, not yet reconciled)
- `PAY-003`: $75.50 (pending, not yet reconciled)
- `PAY-004`: $500.00 (already reconciled to INV-999)

And these test invoices:
- `INV-001`: $150.00 (unpaid)
- `INV-002`: $200.00 (unpaid)
- `INV-003`: $75.50 (unpaid)
- `INV-004`: $500.00 (paid)

## Running Tests

Run all tests:
```bash
dotnet test
```

**Note:** You must implement tests before running `dotnet test` - no tests will execute until you write them.

## Troubleshooting

### Port Already in Use
If port 5000 is already in use:
```bash
lsof -ti:5000 | xargs kill
```

### Swagger Not Loading
- Make sure the API is running (`dotnet run`)
- Try http://localhost:5000/swagger (not https)
- Check the console output for any errors

### Build Errors
- Make sure you've run `dotnet restore` first
- Verify .NET SDK is installed: `dotnet --version`

## Stopping the Server

Press `Ctrl+C` in the terminal where the API is running.
