using Microsoft.AspNetCore.Mvc;
using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.DTOs.ChiTietThuChi;

namespace NganSach.Api.Controllers {
    public class ChiTietThuChiController : ControllerBase
    {
        private readonly BudgetDbContext _context;
        public ChiTietThuChiController(BudgetDbContext context)
        {
            _context = context;
        }

        // GET: api/ChiTietThuChi
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.ChiTietThuChis
                .Select(x => new
                {
                    x.MaCT,
                    x.MaPhieu,
                    x.MaDM,
                    SoTien = x.SoTien.Value,
                    NoiDung = x.NoiDung.Value
                })
                .ToListAsync();
            return Ok(list);
        }

        // GET: api/ChiTietThuChi/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ct = await _context.ChiTietThuChis
                .Where(x => x.MaCT == id)
                .Select(x => new
                {
                    x.MaCT,
                    x.MaPhieu,
                    x.MaDM,
                    SoTien = x.SoTien.Value,
                    NoiDung = x.NoiDung.Value
                })
                .FirstOrDefaultAsync();

            if (ct == null)
                return NotFound($"Không tìm thấy chi tiết {id}");
            return Ok(ct);
        }

    
        // POST: api/ChiTietThuChi/{maphieu}
        // Tạo chi tiết cho một phiếu thu/chi 
        [HttpPost("{maphieu}")]
        public async Task<IActionResult> Create(int maphieu, ChiTietThuChiRequest request)
        {
            // Kiểm tra Phiếu có tồn tại không
            var phieu = await _context.PhieuThuChis.FindAsync(maphieu);
            if (phieu == null)
                return NotFound($"Không tìm thấy phiếu có mã {maphieu}");

            var entity = ChiTietThuChi.Create(
                maphieu,
                request.MaDM,
                request.SoTien,
                request.NoiDung
            );
            _context.ChiTietThuChis.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.MaCT }, new
            {
                entity.MaCT,
                entity.MaPhieu,
                entity.MaDM,
                SoTien = entity.SoTien.Value,
                NoiDung = entity.NoiDung.Value
            });
        }

     
        // PUT: api/ChiTietThuChi/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ChiTietThuChiRequest request)
        {
            var ct = await _context.ChiTietThuChis.FindAsync(id);
            if (ct == null)
                return NotFound($"Không tìm thấy chi tiết {id}");

            ct.Update(
                request.SoTien,
                request.NoiDung
            );

            // Nếu cập nhật danh mục
            ct.GetType().GetProperty("MaDM")!.SetValue(ct, request.MaDM);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                ct.MaCT,
                ct.MaPhieu,
                ct.MaDM,
                SoTien = ct.SoTien.Value,
                NoiDung = ct.NoiDung.Value
            });
        }

        // DELETE: api/ChiTietThuChi/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ct = await _context.ChiTietThuChis.FindAsync(id);
            if (ct == null)
                return NotFound($"Không tìm thấy chi tiết {id}");
            _context.ChiTietThuChis.Remove(ct);
            await _context.SaveChangesAsync();
            return Ok($"Đã xóa chi tiết {id}");
        }
    }
}
