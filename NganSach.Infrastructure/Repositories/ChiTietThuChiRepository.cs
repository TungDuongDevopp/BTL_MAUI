using NganSach.Domain.Entities;

using NganSach.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.Interfaces.Repositories;
namespace NganSach.Infrastructure.Repositories
{
    public class ChiTietThuChiRepository : IChiTietThuChiRepository
    {
        private readonly BudgetDbContext _context;

        public ChiTietThuChiRepository(BudgetDbContext context)
        {
            _context = context;
        }

        public async Task<ChiTietThuChi?> GetByIdAsync(int id)
        {
            return await _context.ChiTietThuChis
                .FirstOrDefaultAsync(x => x.MaCT == id);
        }

        public async Task<List<ChiTietThuChi>> GetAllByPhieuAsync(int phieuId)
        {
            return await _context.ChiTietThuChis
                .Where(x => x.MaPhieu == phieuId)
                .ToListAsync();
        }

        public async Task AddAsync(ChiTietThuChi entity)
        {
            await _context.ChiTietThuChis.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ChiTietThuChi entity)
        {
            _context.ChiTietThuChis.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ct = await GetByIdAsync(id);
            if (ct != null)
            {
                _context.ChiTietThuChis.Remove(ct);
                await _context.SaveChangesAsync();
            }
        }
    }
}
