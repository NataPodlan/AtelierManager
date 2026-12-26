using AtelierManager.API.DTOs;
using AtelierManager.API.Repositories;

namespace AtelierManager.API.Services;

public class ClientService
{
    private readonly ClientRepository _repository;

    private static readonly string[] AllowedStatuses =
    {
        "Новый",
        "Обычный",
        "VIP",
        "Черный список"
    };

    public ClientService(ClientRepository repository)
    {
        _repository = repository;
    }

    // Проверяет наличие статуса в перечне допустимых значений
    private static void ValidateStatus(string status)
    {
        if (!AllowedStatuses.Contains(status))
        {
            throw new ArgumentException("Некорректный статус клиента");
        }
    }
    
    public async Task<List<ClientListDto>> GetAllAsync(string? search, string? status)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        status = string.IsNullOrWhiteSpace(status) ? null : status.Trim();
        if (status != null)
        {
            ValidateStatus(status);
        }

        return await _repository.GetAllAsync(search, status);
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<bool> UpdateStatusAsync(int id, ClientStatusRequestDto request)
    {
        string status = request.Status.Trim();
        ValidateStatus(status);

        return await _repository.UpdateStatusAsync(id, status);
    }

    public async Task<List<ClientApplicationDto>?> GetApplicationsAsync(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return null;
        }

        return await _repository.GetApplicationsAsync(id);
    }

    public async Task<List<ClientOrderDto>?> GetOrdersAsync(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return null;
        }

        return await _repository.GetOrdersAsync(id);
    }
}