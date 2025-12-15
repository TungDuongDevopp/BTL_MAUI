using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories
{
    public interface IDanhMucThuChiRepository
    {
        Task<DanhMucThuChi?> GetByIdAsync(int id);
        Task<IEnumerable<DanhMucThuChi>> GetAllAsync();
        Task<IEnumerable<DanhMucThuChi>> GetByLoaiAsync(string loai);

        Task AddAsync(DanhMucThuChi entity);
        Task UpdateAsync(DanhMucThuChi entity);
        Task DeleteAsync(int id);
    }
}
