using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories
{
    public interface IDoiTuongRepository
    {
        Task<DoiTuong?> GetByIdAsync(int id);
        Task<IEnumerable<DoiTuong>> GetAllAsync();
        Task<IEnumerable<DoiTuong>> SearchAsync(string? name = null, string? loaiDT = null, string? phone = null);

        Task AddAsync(DoiTuong entity);
        Task UpdateAsync(DoiTuong entity);
        Task DeleteAsync(int id);
    }
}
