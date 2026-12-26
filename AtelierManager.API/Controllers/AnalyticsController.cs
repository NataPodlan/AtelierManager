using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using AtelierManager.API.DTOs;
using AtelierManager.API.Services;

namespace AtelierManager.API.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _service;

    public AnalyticsController(AnalyticsService service)
    {
        _service = service;
    }

    /// <summary>
    /// Определение наиболее востребованных моделей одежды за период
    /// </summary>
    [HttpGet("popular-models")]
    public async Task<ActionResult<List<ModelPopularityDto>>> GetPopularModels(
        [FromQuery, Required] DateTime? dateFrom,
        [FromQuery, Required] DateTime? dateTo,
        [FromQuery, Range(1, 100)] int top = 10)
    {
        try
        {
            var models = await _service.GetPopularModelsAsync(dateFrom!.Value, dateTo!.Value, top);

            return Ok(models);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Анализ выручки ателье по месяцам за выбранный период
    /// </summary>
    [HttpGet("monthly-revenue")]
    public async Task<ActionResult<List<MonthlyRevenueDto>>> GetMonthlyRevenue(
        [FromQuery, Required] DateTime? dateFrom,
        [FromQuery, Required] DateTime? dateTo)
    {
        try
        {
            var revenue = await _service.GetMonthlyRevenueAsync(dateFrom!.Value, dateTo!.Value);

            return Ok(revenue);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}