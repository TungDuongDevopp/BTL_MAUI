using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories;

public interface IPhanQuyenRepository
{
    Task<PhanQuyen?> GetByIdAsync(int id);
    Task<List<PhanQuyen>> GetAllAsync();
    Task AddAsync(PhanQuyen role);
    Task UpdateAsync(PhanQuyen role);
    Task DeleteAsync(int id);
}

