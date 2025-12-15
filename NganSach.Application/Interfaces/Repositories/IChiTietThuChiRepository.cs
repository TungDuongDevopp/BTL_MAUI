using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories
{
    public interface IChiTietThuChiRepository
    {
        Task<ChiTietThuChi?> GetByIdAsync(int id);
        Task<List<ChiTietThuChi>> GetAllByPhieuAsync(int phieuId);

        Task AddAsync(ChiTietThuChi entity);
        Task UpdateAsync(ChiTietThuChi entity);
        Task DeleteAsync(int id);
    }
}
