using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases
{
    
    public interface IPhanQuyenService
    {
        Task<IEnumerable<PhanQuyen>> GetAllAsync();
        Task<PhanQuyen?> GetByIdAsync(int id);
        Task AddAsync(PhanQuyen entity);
        Task UpdateAsync(PhanQuyen entity);
        Task DeleteAsync(int id);
    }
}
