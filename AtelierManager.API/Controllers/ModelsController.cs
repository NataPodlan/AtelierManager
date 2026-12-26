using System.ComponentModel.DataAnnotations;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/models")]
public class ModelsController : ControllerBase
{
    private readonly ModelService _service;

    public ModelsController(ModelService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получение списка моделей одежды
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ModelDto>>> GetAll(
        [FromQuery, StringLength(100)] string? search = null,
        [FromQuery, Range(1, int.MaxValue)] int? categoryId = null)
    {
        var models = await _service.GetAllAsync(search, categoryId);

        return Ok(models);
    }

    /// <summary>
    /// Получение подробной информации о модели одежды
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ModelDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор модели");
        }

        var model = await _service.GetByIdAsync(id);

        if (model == null)
        {
            return NotFound("Модель одежды не найдена");
        }

        return Ok(model);
    }

    /// <summary>
    /// Добавление новой модели одежды
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ModelDto>> Create(ModelRequestDto request)
    {
        try
        {
            int id = await _service.CreateAsync(request);
            var model = await _service.GetByIdAsync(id);

            return CreatedAtAction(nameof(GetById), new { id }, model);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Редактирование модели одежды
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ModelRequestDto request)
    {
        if (id <= 0)
        {
            return BadRequest("Некорректный идентификатор модели");
        }

        try
        {
            bool updated = await _service.UpdateAsync(id, request);

            if (!updated)
            {
                return NotFound("Модель одежды не найдена");
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}