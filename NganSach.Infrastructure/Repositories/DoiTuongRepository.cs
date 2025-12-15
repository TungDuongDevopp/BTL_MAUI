using Microsoft.EntityFrameworkCore;
using NganSach.Domain.Entities;

using NganSach.Infrastructure.Persistence;
using NganSach.Core.Interfaces.Repositories;

namespace NganSach.Infrastructure.Repositories;

public class DoiTuongRepository : IDoiTuongRepository
{
    private readonly BudgetDbContext _context;

    public DoiTuongRepository(BudgetDbContext context)
    {
        _context = context;
    }

    public async Task<DoiTuong?> GetByIdAsync(int id)
    {
        return await _context.DoiTuongs.FindAsync(id);
    }

    public async Task<IEnumerable<DoiTuong>> GetAllAsync()
    {
        return await _context.DoiTuongs.ToListAsync();
    }

    public async Task<IEnumerable<DoiTuong>> SearchAsync(string? name = null, string? loaiDT = null, string? phone = null)
    {
        var query = _context.DoiTuongs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.TenDT.Contains(name));

        if (!string.IsNullOrWhiteSpace(loaiDT))
            query = query.Where(x => x.LoaiDT == loaiDT);

        if (!string.IsNullOrWhiteSpace(phone))
            query = query.Where(x => x.SoDienThoai.Contains(phone));

        return await query.ToListAsync();
    }

    public async Task AddAsync(DoiTuong entity)
    {
        await _context.DoiTuongs.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DoiTuong entity)
    {
        _context.DoiTuongs.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await GetByIdAsync(id);
        if (item != null)
        {
            _context.DoiTuongs.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
