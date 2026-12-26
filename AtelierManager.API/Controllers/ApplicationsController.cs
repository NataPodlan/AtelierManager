using System.ComponentModel.DataAnnotations;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationService _service;

    public ApplicationsController(ApplicationService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка заявок
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ApplicationListDto>>> GetAll(
        [FromQuery] string? search = null, 
        [FromQuery] int? statusId = null, 
        [FromQuery] int? clientId = null, 
        [FromQuery] DateTime? dateFrom = null, 
        [FromQuery] DateTime? dateTo = null)
    {
        try
        {
            var applications = await _service.GetAllAsync(search, statusId, clientId, dateFrom, dateTo);
            return Ok(applications);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Получение подробной информации о заявке
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заявки");
        }

        var application = await _service.GetByIdAsync(id);

        if (application == null)
        {
            return NotFound("Заявка не найдена");
        }

        return Ok(application);
    }

    /// <summary>
    /// Получение истории изменения статусов заявки
    /// </summary>
    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<List<StatusHistoryDto>>> GetHistory(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заявки");
        }

        var history = await _service.GetHistoryAsync(id);

        if (history == null)
        {
            return NotFound("Заявка не найдена");
        }

        return Ok(history);
    }

    /// <summary>
    /// Одобрение заявки с автоматическим созданием заказа
    /// </summary>
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(
        int id, ApplicationApproveDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заявки");
        }

        try
        {
            int orderId = await _service.ApproveAsync(id, request);

            return CreatedAtAction(
                nameof(OrdersController.GetById),
                "Orders",
                new { id = orderId },
                new { orderId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict("Заказ по данной заявке уже существует");
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50009)
        {
            return HandleDecisionError(ex);
        }
    }

    /// <summary>
    /// Отклонение заявки
    /// </summary>
    [HttpPost("{id:int}/reject")]
    public async Task<IActionResult> Reject(
    int id, ApplicationDecisionDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор заявки");
        }

        try
        {
            await _service.RejectAsync(id, request);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is >= 50001 and <= 50005)
        {
            return HandleDecisionError(ex);
        }
    }

    // Обработка исключений при рассмотрении заявки
    private IActionResult HandleDecisionError(SqlException ex)
    {
        return ex.Number switch
        {
            50001 => NotFound(ex.Message),
            50002 => BadRequest(ex.Message),
            50003 => Conflict(ex.Message),
            50004 => Conflict(ex.Message),
            50007 => BadRequest(ex.Message),
            _ => Problem("Ошибка рассмотрения заявки")
        };
    }
}