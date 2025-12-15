using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases;

public interface IPhieuThuChiService
{
    Task<IEnumerable<PhieuThuChi>> GetAllAsync();
    Task<PhieuThuChi?> GetByIdAsync(int id);
    Task<IEnumerable<PhieuThuChi>> GetByDateAsync(DateTime from, DateTime to);
    Task<IEnumerable<PhieuThuChi>> GetByUserAsync(int maND);
    Task AddAsync(PhieuThuChi entity);
    Task UpdateAsync(PhieuThuChi entity);
    Task DeleteAsync(int id);
}
