using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories;

public interface INguoiDungRepository
{
    Task<NguoiDung?> GetByIdAsync(int id);
    Task<NguoiDung?> GetByUsernameAsync(string username);
    Task<List<NguoiDung>> GetAllAsync();
    Task AddAsync(NguoiDung user);
    Task UpdateAsync(NguoiDung user);
    Task DeleteAsync(int id);
    Task<List<NguoiDung>> SearchAsync(string? name = null, int? role = null);
}
