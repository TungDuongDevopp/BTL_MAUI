using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;

namespace NganSach.Core.Services;

public class PhieuThuChiService : IPhieuThuChiService
{
    private readonly IPhieuThuChiRepository _repository;

    public PhieuThuChiService(IPhieuThuChiRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PhieuThuChi>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<PhieuThuChi?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<PhieuThuChi>> GetByDateAsync(DateTime from, DateTime to)
    {
        return await _repository.GetByDateAsync(from, to);
    }

    public async Task<IEnumerable<PhieuThuChi>> GetByUserAsync(int maND)
    {
        return await _repository.GetByUserAsync(maND);
    }

    public async Task AddAsync(PhieuThuChi entity)
    {
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(PhieuThuChi entity)
    {
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
