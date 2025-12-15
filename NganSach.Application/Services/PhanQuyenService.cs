using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;

namespace NganSach.Core.Services;

public class PhanQuyenService : IPhanQuyenService
{
    private readonly IPhanQuyenRepository _phanQuyenRepository;

    public PhanQuyenService(IPhanQuyenRepository repo)
    {
        _phanQuyenRepository = repo;
    }

    public async Task<IEnumerable<PhanQuyen>> GetAllAsync()
    {
        return await _phanQuyenRepository.GetAllAsync();
    }

    public async Task<PhanQuyen?> GetByIdAsync(int id)
    {
        return await _phanQuyenRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(PhanQuyen entity)
    {
        await _phanQuyenRepository.AddAsync(entity);
    }

    public async Task UpdateAsync(PhanQuyen entity)
    {
        await _phanQuyenRepository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _phanQuyenRepository.DeleteAsync(id);
    }
}
