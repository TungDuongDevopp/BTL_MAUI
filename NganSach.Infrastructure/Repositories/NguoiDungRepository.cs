using Microsoft.EntityFrameworkCore;
using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;
using NganSach.Core.Interfaces.Repositories;

namespace NganSach.Infrastructure.Repositories;

public class NguoiDungRepository : INguoiDungRepository
{
    private readonly BudgetDbContext _context;

    public NguoiDungRepository(BudgetDbContext context)
    {
        _context = context;
    }

    public async Task<NguoiDung?> GetByIdAsync(int id)
    {
        return await _context.NguoiDungs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaND == id);
    }

    public async Task<NguoiDung?> GetByUsernameAsync(string username)
    {
        return await _context.NguoiDungs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenDangNhap == username);
    }

    public async Task<List<NguoiDung>> GetAllAsync()
    {
        return await _context.NguoiDungs
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(NguoiDung user)
    {
        await _context.NguoiDungs.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(NguoiDung user)
    {
        _context.NguoiDungs.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var nd = await _context.NguoiDungs.FirstOrDefaultAsync(x => x.MaND == id);

        if (nd != null)
        {
            _context.NguoiDungs.Remove(nd);
            await _context.SaveChangesAsync();
        }
    }


    public async Task<List<NguoiDung>> SearchAsync(string? name, int? role)
    {
        var query = _context.NguoiDungs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.HoTen.Value != null && x.HoTen.Value.Contains(name));

        if (role.HasValue)
            query = query.Where(x => x.MaQuyen == role);

        return await query.ToListAsync();
    }
}
