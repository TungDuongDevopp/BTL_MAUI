using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases
{
    public interface IDanhMucThuChiService
    {
        Task<IEnumerable<DanhMucThuChi>> GetAllAsync();
        Task<IEnumerable<DanhMucThuChi>> GetByLoaiAsync(string loai);
        Task<DanhMucThuChi?> GetByIdAsync(int id);
        Task AddAsync(DanhMucThuChi entity);
        Task UpdateAsync(DanhMucThuChi entity);
        Task DeleteAsync(int id);
    }
}
