using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/production")]
public class ProductionController : ControllerBase
{
    private readonly ProductionService _service;

    public ProductionController(ProductionService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка производственных сотрудников
    /// </summary>
    [HttpGet("employees")]
    public async Task<ActionResult<List<EmployeeDto>>> GetEmployees()
    {
        return Ok(await _service.GetEmployeesAsync());
    }

    /// <summary>
    /// Формирование производственного задания и передача заказа в производство
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(ProductionRequestDto request)
    {
        try
        {
            int id = await _service.CreateAsync(request);

            return StatusCode(201, new { taskId = id });
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict("Производственное задание уже существует");
        }
        catch (SqlException ex) when (ex.Number is 50401 or 50403 or 50405 or 50406 or 50407)
        {
            return ex.Number switch
            {
                50401 => NotFound(ex.Message),
                50403 => Conflict(ex.Message),
                50405 => Conflict(ex.Message),
                50406 => BadRequest(ex.Message),
                50407 => BadRequest(ex.Message),
                _ => Problem()
            };
        }
    }

    /// <summary>
    /// Получение производственного задания и этапов его выполнения
    /// </summary>
    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<ProductionTaskDto>> GetByOrder(int orderId)
    {
        if (orderId <= 0)
        {
            return BadRequest("Некорректный идентификатор заказа");
        }

        var task = await _service.GetByOrderAsync(orderId);

        if (task == null)
        {
            return NotFound("Производственное задание не найдено");
        }

        return Ok(task);
    }

    /// <summary>
    /// Регистрация начала производственного этапа
    /// </summary>
    [HttpPut("stages/{id:int}/start")]
    public async Task<IActionResult> StartStage(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор этапа");
        }

        try
        {
            await _service.StartStageAsync(id);

            return NoContent();
        }
        catch (SqlException ex) when (ex.Number is >= 50501 and <= 50506)
        {
            return HandleStageError(ex);
        }
    }

    /// <summary>
    /// Регистрация завершения производственного этапа
    /// </summary>
    [HttpPut("stages/{id:int}/complete")]
    public async Task<IActionResult> CompleteStage(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор этапа");
        }

        try
        {
            await _service.CompleteStageAsync(id);

            return NoContent();
        }
        catch (SqlException ex) when (ex.Number is >= 50501 and <= 50506)
        {
            return HandleStageError(ex);
        }
    }

    // Формирование ответа при ошибке изменения этапа
    private IActionResult HandleStageError(SqlException ex)
    {
        return ex.Number switch
        {
            50501 => NotFound(ex.Message),
            50502 => Conflict(ex.Message),
            50503 => Conflict(ex.Message),
            50504 => Conflict(ex.Message),
            50505 => Conflict(ex.Message),
            50506 => Conflict(ex.Message),
            _ => Problem()
        };
    }
}