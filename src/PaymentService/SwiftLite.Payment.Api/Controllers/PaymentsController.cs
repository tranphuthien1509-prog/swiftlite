
using Microsoft.AspNetCore.Mvc;
using SwiftLite.Payment.Application.DTOs;
using SwiftLite.Payment.Application.Interfaces;

namespace SwiftLite.Payment.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // POST: api/payments
    [HttpPost]
    public async Task<IActionResult> CreatePayment(
        [FromBody] CreatePaymentRequest request)
    {
        try
        {
            var payment = await _paymentService.CreatePaymentAsync(request);

            return CreatedAtAction(
                nameof(GetPaymentById),
                new { id = payment.Id },
                payment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    // GET: api/payments/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPaymentById(Guid id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment);
    }

    // POST: api/payments/{id}/refund
    [HttpPost("{id:guid}/refund")]
    public async Task<IActionResult> CreateRefund(
        Guid id,
        [FromBody] CreateRefundRequest request)
    {
        var refund = await _paymentService.CreateRefundAsync(id, request);

        return Ok(refund);
    }
}
