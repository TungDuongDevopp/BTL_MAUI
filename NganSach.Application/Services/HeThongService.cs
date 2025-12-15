using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;

namespace NganSach.Core.Services;

public class HeThongService : IHeThongService
{
    private readonly IHeThongRepository _repository;

    public HeThongService(IHeThongRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<HeThong>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<HeThong?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(HeThong entity)
    {
        await _repository.AddAsync(entity);
    }
}
