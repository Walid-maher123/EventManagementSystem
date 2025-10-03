using DTOs.PayPalDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer.IServicesAbstraction.IPayPal;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service) => _service = service;

    [HttpPost("create")]
    //[Authorize] // أو [Authorize(Roles="Attendee")]
    public async Task<IActionResult> Create([FromBody] StartPaymentDTO dto, CancellationToken ct)
    {
        var approvalUrl = await _service.StartPaymentAsync(dto.UserId, dto.EventId, dto.Amount, ct);
        return Ok(new { approvalUrl });
    }

    [HttpGet("success")]
    public async Task<IActionResult> Success([FromQuery] string token, [FromQuery] int userId, [FromQuery] int eventId)
    {
        var ok = await _service.ConfirmPaymentAsync(token, userId, eventId);
        if (!ok) return BadRequest("Payment capture failed");
        return Ok("Payment completed successfully");
    }

    [HttpGet("cancel")]
    public IActionResult Cancel() => BadRequest("Payment cancelled by user");
}

