using AtelierManager.API.DTOs;
using AtelierManager.API.Models;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class ModelService
{
    private readonly ModelRepository _repository;
    private readonly CategoryRepository _categoryRepository;

    public ModelService(ModelRepository repository, CategoryRepository categoryRepository)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
    }

    // Проверка точности базовой стоимости и существования категории модели
    private async Task ValidateAsync(ModelRequestDto request)
    {
        if (decimal.Round(request.BasePrice!.Value, 2) != request.BasePrice.Value)
        {
            throw new ArgumentException("Стоимость должна содержать не более двух знаков после запятой");
        }

        if (!await _categoryRepository.ExistsAsync(request.CategoryId))
        {
            throw new ArgumentException("Указанная категория не существует");
        }
    }

    // Формирование объекта модели и подготовка входных данных
    private static ClothingModel PrepareModel(ModelRequestDto request)
    {
        return new ClothingModel
        {
            ModelName = request.ModelName.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Sketch = string.IsNullOrWhiteSpace(request.Sketch) ? null : request.Sketch.Trim(),
            RecommendedMaterials = string.IsNullOrWhiteSpace(request.RecommendedMaterials) ? null : request.RecommendedMaterials.Trim(),
            BasePrice = request.BasePrice!.Value,
            CategoryId = request.CategoryId
        };
    }

    public async Task<List<ModelDto>> GetAllAsync(string? search, int? categoryId)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        return await _repository.GetAllAsync(search, categoryId);
    }

    public async Task<ModelDto?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(ModelRequestDto request)
    {
        await ValidateAsync(request);

        var model = PrepareModel(request);

        return await _repository.CreateAsync(model);
    }

    public async Task<bool> UpdateAsync(int id, ModelRequestDto request)
    {
        await ValidateAsync(request);

        var model = PrepareModel(request);
        model.ModelId = id;

        return await _repository.UpdateAsync(model);
    }
}