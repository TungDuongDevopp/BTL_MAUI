using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases;

public interface INguoiDungService
{
    Task<NguoiDung?> LoginAsync(string username, string password);
    Task<IEnumerable<NguoiDung>> GetAllUsersAsync();
    Task<NguoiDung?> GetByIdAsync(int id);
    Task AddUserAsync(NguoiDung user);
    Task UpdateUserAsync(NguoiDung user);
    Task DeleteUserAsync(int id);
}
