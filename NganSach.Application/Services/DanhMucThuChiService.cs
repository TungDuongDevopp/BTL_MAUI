using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Usecases;
using NganSach.Core.Interfaces.Repositories;

namespace NganSach.Core.Services;

public class DanhMucThuChiService : IDanhMucThuChiService
{
    private readonly IDanhMucThuChiRepository _repository;

    public DanhMucThuChiService(IDanhMucThuChiRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DanhMucThuChi>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<DanhMucThuChi>> GetByLoaiAsync(string loai)
    {
        return await _repository.GetByLoaiAsync(loai);
    }

    public async Task<DanhMucThuChi?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(DanhMucThuChi entity)
    {
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(DanhMucThuChi entity)
    {
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
