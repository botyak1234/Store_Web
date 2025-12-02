using Microsoft.AspNetCore.Mvc;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    [HttpPost("process")]
    public IActionResult Process([FromBody] ProcessPaymentRequest req)
    {
        return Accepted(new { PaymentId = Guid.NewGuid(), Success = true });
    }

    [HttpPost("compensate")]
    public IActionResult Compensate([FromBody] CompensatePaymentRequest req)
    {
        return Ok();
    }
}

public record ProcessPaymentRequest(Guid OrderId, decimal Amount);
public record CompensatePaymentRequest(Guid OrderId, string Reason);
