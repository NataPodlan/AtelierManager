using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;
using System.ComponentModel.DataAnnotations;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/cancellations")]
public class CancellationsController : ControllerBase
{
    private readonly CancellationService _service;

    public CancellationsController(CancellationService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка запросов на отмену заказов
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CancellationListDto>>> GetAll([FromQuery, StringLength(30)] string? status = null)
    {
        try
        {
            var cancellations = await _service.GetAllAsync(status);

            return Ok(cancellations);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Получение подробной информации о запросе на отмену заказа
    /// </summary>
    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<CancellationDto>> GetByOrder(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        var cancellation = await _service.GetByOrderAsync(orderId);

        if (cancellation == null)
        {
            return NotFound("Запрос на отмену заказа не найден");
        }

        return Ok(cancellation);
    }

    /// <summary>
    /// Одобрение запроса на отмену заказа
    /// </summary>
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id, CancellationApproveDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор запроса");
        }

        try
        {
            await _service.ApproveAsync(id, request);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 50801 or 50804 or 50805 or 50806)
        {
            return ex.Number switch
            {
                50801 => NotFound(ex.Message),
                50804 => Conflict(ex.Message),
                50805 => Conflict(ex.Message),
                50806 => BadRequest(ex.Message),
                _ => Problem()
            };
        }
    }

    /// <summary>
    /// Отклонение запроса на отмену заказа
    /// </summary>
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, CancellationRejectDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор запроса");
        }

        try
        {
            await _service.RejectAsync(id, request);

            return NoContent();
        }
        catch (SqlException ex) when (ex.Number is 50901 or 50904)
        {
            return ex.Number switch
            {
                50901 => NotFound(ex.Message),
                50904 => Conflict(ex.Message),
                _ => Problem()
            };
        }
    }
}