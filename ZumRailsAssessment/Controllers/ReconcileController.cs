using Microsoft.AspNetCore.Mvc;

namespace ZumRailsAssessment.Controllers;

[ApiController]
[Route("api")]
public class ReconcileController : ControllerBase
{
    [HttpPost("reconcile")]
    [HttpGet("reconcile")]
    public IActionResult Reconcile()
    {
        // If we reach here, the middleware allowed the request (reconciliation succeeded)
        return Ok(new { status = "reconciled", message = "Payment reconciled successfully" });
    }
}
