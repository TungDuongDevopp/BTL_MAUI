using NganSach.Domain.Entities;

namespace NganSach.Core.Interfaces.Repositories
{
    public interface IHeThongRepository
    {
        Task<IEnumerable<HeThong>> GetAllAsync();
        Task<HeThong?> GetByIdAsync(int id);
        Task AddAsync(HeThong entity);
    }
}
