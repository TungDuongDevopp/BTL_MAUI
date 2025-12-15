using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases
{
    public interface IChiTietThuChiService
    {
        Task<IEnumerable<ChiTietThuChi>> GetAllByPhieuAsync(int maPhieu);
        Task<ChiTietThuChi?> GetByIdAsync(int id);
        Task AddAsync(ChiTietThuChi entity);
        Task UpdateAsync(ChiTietThuChi entity);
        Task DeleteAsync(int id);
    }
}
