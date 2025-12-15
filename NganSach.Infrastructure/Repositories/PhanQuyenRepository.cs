using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.Interfaces.Repositories;
namespace NganSach.Infrastructure.Repositories;

public class PhanQuyenRepository : IPhanQuyenRepository
{
    private readonly BudgetDbContext _context;

    public PhanQuyenRepository(BudgetDbContext context)
    {
        _context = context;
    }

    public async Task<PhanQuyen?> GetByIdAsync(int id)
    {
        return await _context.PhanQuyens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaQuyen == id);
    }

    public async Task<List<PhanQuyen>> GetAllAsync()
    {
        return await _context.PhanQuyens
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(PhanQuyen role)
    {
        await _context.PhanQuyens.AddAsync(role);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PhanQuyen role)
    {
        _context.PhanQuyens.Update(role);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var entity = await _context.PhanQuyens
            .FirstOrDefaultAsync(x => x.MaQuyen == id);

        if (entity != null)
        {
            _context.PhanQuyens.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

}
