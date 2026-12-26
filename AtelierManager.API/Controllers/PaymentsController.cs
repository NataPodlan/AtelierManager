using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _service;

    public PaymentsController(PaymentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Регистрация платежа по заказу
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(PaymentRequestDto request)
    {
        try
        {
            int id = await _service.CreateAsync(request);

            return StatusCode(201, new { paymentId = id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 50301 or 50303 or 50305 or 50306)
        {
            return ex.Number switch
            {
                50301 => NotFound(ex.Message),
                50303 => Conflict(ex.Message),
                50305 => BadRequest(ex.Message),
                50306 => BadRequest(ex.Message),
                _ => Problem()
            };
        }
    }

    /// <summary>
    /// Получение списка платежей и сводной информации об оплате заказа
    /// </summary>
    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<OrderPaymentSummaryDto>> GetByOrder(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        var payments = await _service.GetByOrderAsync(orderId);

        if (payments == null)
        {
            return NotFound("Заказ не найден");
        }

        return Ok(payments);
    }
}