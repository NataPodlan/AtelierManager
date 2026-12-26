using System.ComponentModel.DataAnnotations;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;

    public OrdersController(OrderService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка заказов
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<OrderListDto>>> GetAll(
        [FromQuery, StringLength(150)] string? search = null,
        [FromQuery, Range(1, int.MaxValue)] int? statusId = null,
        [FromQuery, Range(1, int.MaxValue)] int? clientId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        try
        {
            var orders = await _service.GetAllAsync(search, statusId, clientId, dateFrom, dateTo);

            return Ok(orders);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Получение подробной информации о заказе
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        var order = await _service.GetByIdAsync(id);

        if (order == null)
        {
            return NotFound("Заказ не найден");
        }

        return Ok(order);
    }

    /// <summary>
    /// Получение истории изменения статусов заказа
    /// </summary>
    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<List<StatusHistoryDto>>> GetHistory(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        var history = await _service.GetHistoryAsync(id);

        if (history == null)
        {
            return NotFound("Заказ не найден");
        }

        return Ok(history);
    }

    /// <summary>
    /// Выдача готового заказа клиенту
    /// </summary>
    [HttpPost("{id:int}/issue")]
    public async Task<IActionResult> Issue(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        try
        {
            await _service.IssueAsync(id);

            return NoContent();
        }
        catch (SqlException ex) when (ex.Number is >= 50601 and <= 50604)
        {
            return ex.Number switch
            {
                50601 => NotFound(ex.Message),
                50603 => Conflict(ex.Message),
                50604 => Conflict(ex.Message),
                _ => Problem()
            };
        }
    }
}