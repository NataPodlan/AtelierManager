using AtelierManager.API.DTOs;
using AtelierManager.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly ClientService _service;

    public ClientsController(ClientService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка клиентов
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ClientListDto>>> GetAll([FromQuery] string? search = null, [FromQuery] string? status = null)
    {
        try
        {
            var clients = await _service.GetAllAsync(search, status);

            return Ok(clients);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Получение подробной информации о клиенте
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор клиента");
        }

        var client = await _service.GetByIdAsync(id);

        if (client == null)
        {
            return NotFound("Клиент не найден");
        }

        return Ok(client);
    }

    /// <summary>
    /// Изменение статуса клиента
    /// </summary>
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
    int id, ClientStatusRequestDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор клиента");
        }

        try
        {
            bool updated = await _service.UpdateStatusAsync(id, request);

            if (!updated)
            {
                return NotFound("Клиент не найден");
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Получение списка заявок клиента
    /// </summary>
    [HttpGet("{id:int}/applications")]
    public async Task<ActionResult<List<ClientApplicationDto>>> GetApplications(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор клиента");
        }

        var applications = await _service.GetApplicationsAsync(id);

        if (applications == null)
        {
            return NotFound("Клиент не найден");
        }

        return Ok(applications);
    }

    /// <summary>
    /// Получение списка заказов клиента
    /// </summary>
    [HttpGet("{id:int}/orders")]
    public async Task<ActionResult<List<ClientOrderDto>>> GetOrders(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор клиента");
        }

        var orders = await _service.GetOrdersAsync(id);

        if (orders == null)
        {
            return NotFound("Клиент не найден");
        }

        return Ok(orders);
    }
}