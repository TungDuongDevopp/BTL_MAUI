using NganSach.Domain.Entities;

using NganSach.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.Interfaces.Repositories;
namespace NganSach.Infrastructure.Repositories;

public class DanhMucThuChiRepository : IDanhMucThuChiRepository
{
    private readonly BudgetDbContext _context;

    public DanhMucThuChiRepository(BudgetDbContext context)
    {
        _context = context;
    }

    public async Task<DanhMucThuChi?> GetByIdAsync(int id)
    {
        return await _context.DanhMucThuChis.FindAsync(id);
    }

    public async Task<IEnumerable<DanhMucThuChi>> GetAllAsync()
    {
        return await _context.DanhMucThuChis.ToListAsync();
    }

    public async Task<IEnumerable<DanhMucThuChi>> GetByLoaiAsync(string loai)
    {
        return await _context.DanhMucThuChis
            .Where(x => x.Loai == loai)
            .ToListAsync();
    }

    public async Task AddAsync(DanhMucThuChi entity)
    {
        await _context.DanhMucThuChis.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DanhMucThuChi entity)
    {
        _context.DanhMucThuChis.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var dm = await GetByIdAsync(id);
        if (dm != null)
        {
            _context.DanhMucThuChis.Remove(dm);
            await _context.SaveChangesAsync();
        }
    }
}
