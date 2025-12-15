using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;

namespace NganSach.Core.Services;

public class DoiTuongService : IDoiTuongService
{
    private readonly IDoiTuongRepository _repository;

    public DoiTuongService(IDoiTuongRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DoiTuong>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<DoiTuong?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<DoiTuong>> SearchAsync(string? name = null, string? loaiDT = null, string? phone = null)
    {
        return await _repository.SearchAsync(name, loaiDT, phone);
    }

    public async Task AddAsync(DoiTuong entity)
    {
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(DoiTuong entity)
    {
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
