using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Usecases;

public interface IHeThongService
{
    Task<IEnumerable<HeThong>> GetAllAsync();
    Task<HeThong?> GetByIdAsync(int id);
    Task AddAsync(HeThong entity);
}
