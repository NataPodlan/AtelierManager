using AtelierManager.API.DTOs;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class AnalyticsService
{
    private readonly AnalyticsRepository _repository;

    public AnalyticsService(AnalyticsRepository repository)
    {
        _repository = repository;
    }

    // Определение наиболее востребованных моделей одежды
    public async Task<List<ModelPopularityDto>> GetPopularModelsAsync(DateTime dateFrom, DateTime dateTo, int top)
    {
        dateFrom = dateFrom.Date;
        dateTo = dateTo.Date;

        // Проверка корректности периода
        if (dateFrom > dateTo)
        {
            throw new ArgumentException("Начальная дата не может быть позже конечной");
        }

        return await _repository.GetPopularModelsAsync(dateFrom, dateTo, top);
    }

    // Анализ выручки ателье по месяцам
    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(DateTime dateFrom, DateTime dateTo)
    {
        dateFrom = dateFrom.Date;
        dateTo = dateTo.Date;

        // Проверка корректности периода
        if (dateFrom > dateTo)
        {
            throw new ArgumentException("Начальная дата не может быть позже конечной");
        }

        return await _repository.GetMonthlyRevenueAsync(dateFrom, dateTo);
    }
}