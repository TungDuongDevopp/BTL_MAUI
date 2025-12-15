using Microsoft.EntityFrameworkCore;
using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;
using NganSach.Core.Interfaces.Repositories;
namespace NganSach.Infrastructure.Repositories;

public class PhieuThuChiRepository : IPhieuThuChiRepository
{
    private readonly BudgetDbContext _context;

    public PhieuThuChiRepository(BudgetDbContext context)
    {
        _context = context;
    }

   
    public async Task<IEnumerable<PhieuThuChi>> GetAllAsync()
    {
        return await _context.PhieuThuChis
            .Include(x => x.NguoiDung)
            .Include(x => x.DoiTuong)
            .Include(x => x.ChiTietThuChis)
            .ToListAsync();
    }

  
    public async Task<PhieuThuChi?> GetByIdAsync(int id)
    {
        return await _context.PhieuThuChis
            .Include(x => x.NguoiDung)
            .Include(x => x.DoiTuong)
            .Include(x => x.ChiTietThuChis)
            .FirstOrDefaultAsync(x => x.MaPhieu == id);
    }

   
    public async Task<IEnumerable<PhieuThuChi>> GetByDateAsync(DateTime from, DateTime to)
    {
        return await _context.PhieuThuChis
            .Where(x => x.NgayLap >= from && x.NgayLap <= to)
            .Include(x => x.NguoiDung)
            .Include(x => x.DoiTuong)
            .Include(x => x.ChiTietThuChis)
            .ToListAsync();
    }

    public async Task<IEnumerable<PhieuThuChi>> GetByUserAsync(int maND)
    {
        return await _context.PhieuThuChis
            .Where(x => x.MaND == maND)
            .Include(x => x.NguoiDung)
            .Include(x => x.DoiTuong)
            .Include(x => x.ChiTietThuChis)
            .ToListAsync();
    }

   
    public async Task AddAsync(PhieuThuChi entity)
    {
        await _context.PhieuThuChis.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

   
    public async Task UpdateAsync(PhieuThuChi entity)
    {
        _context.PhieuThuChis.Update(entity);
        await _context.SaveChangesAsync();
    }

   
    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.PhieuThuChis.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
