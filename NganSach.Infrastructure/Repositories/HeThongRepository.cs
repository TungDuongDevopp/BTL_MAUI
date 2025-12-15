using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.Interfaces.Repositories;
namespace NganSach.Infrastructure.Repositories;

public class HeThongRepository : IHeThongRepository
{
    private readonly BudgetDbContext _context;

    public HeThongRepository(BudgetDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<HeThong>> GetAllAsync()
    {
        return await _context.HeThongs.ToListAsync();
    }

    public async Task<HeThong?> GetByIdAsync(int id)
    {
        return await _context.HeThongs.FindAsync(id);
    }

    public async Task AddAsync(HeThong entity)
    {
        await _context.HeThongs.AddAsync(entity);
    }
}
