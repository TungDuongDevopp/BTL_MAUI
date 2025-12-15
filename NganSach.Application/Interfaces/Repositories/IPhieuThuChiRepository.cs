using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories
{
   
   
    public interface IPhieuThuChiRepository
    {
        Task<IEnumerable<PhieuThuChi>> GetAllAsync();
        Task<PhieuThuChi?> GetByIdAsync(int id);
        Task<IEnumerable<PhieuThuChi>> GetByDateAsync(DateTime from, DateTime to);
        Task<IEnumerable<PhieuThuChi>> GetByUserAsync(int maND);
        Task AddAsync(PhieuThuChi entity);
        Task UpdateAsync(PhieuThuChi entity);
        Task DeleteAsync(int id);
    }
}

