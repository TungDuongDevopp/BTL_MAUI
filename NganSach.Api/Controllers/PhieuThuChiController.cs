using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.DTOs.ChiTietThuChi;
using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;

namespace NganSach.Api.Controllers;


[Route("api/[controller]")]
[ApiController]
public class PhieuThuChiController : ControllerBase
{
    private readonly BudgetDbContext _context;
    public PhieuThuChiController(BudgetDbContext context)
    {
        _context = context;
    }


    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.PhieuThuChis
            .Include(p => p.NguoiDung)
            .Include(p => p.DoiTuong)
            .Include(p => p.ChiTietThuChis)
            .Select(p => new PhieuThuChiResponse
            {
                MaPhieu = p.MaPhieu,
                NgayLap = p.NgayLap,
                LoaiPhieu = p.LoaiPhieu,
                MaND = p.MaND,
                MaDT = p.MaDT,
                TongTien = p.TongTien.Value,
                GhiChu = p.GhiChu.Value,

                ChiTiet = p.ChiTietThuChis.Select(ct => new ChiTietThuChiResponse
                {
                    MaCT = ct.MaCT,
                    MaDM = ct.MaDM,
                    NoiDung = ct.NoiDung.Value,
                    SoTien = ct.SoTien.Value
                }).ToList()
            })
            .ToListAsync();

        return Ok(list);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _context.PhieuThuChis
            .Include(x => x.ChiTietThuChis)
            .FirstOrDefaultAsync(x => x.MaPhieu == id);

        if (p == null) return NotFound();

        var response = new PhieuThuChiResponse
        {
            MaPhieu = p.MaPhieu,
            NgayLap = p.NgayLap,
            LoaiPhieu = p.LoaiPhieu,
            MaND = p.MaND,
            MaDT = p.MaDT,
            TongTien = p.TongTien.Value,
            GhiChu = p.GhiChu.Value,
            ChiTiet = p.ChiTietThuChis.Select(ct => new ChiTietThuChiResponse
            {
                MaCT = ct.MaCT,
                MaDM = ct.MaDM,
                NoiDung = ct.NoiDung.Value,
                SoTien = ct.SoTien.Value
            }).ToList()
        };

        return Ok(response);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(PhieuThuChiRequest request)
    {
        // 1. Tạo phiếu (domain)
        var phieu = PhieuThuChi.Create(
            request.LoaiPhieu,
            request.MaND,
            request.MaDT ?? 0,
            request.GhiChu ?? ""
        );

        // Add để lấy MaPhieu từ EF
        _context.PhieuThuChis.Add(phieu);
        await _context.SaveChangesAsync();

        // 2. Thêm chi tiết
        decimal total = 0m;
        foreach (var ct in request.ChiTiet)
        {
            var chitiet = ChiTietThuChi.Create(
                phieu.MaPhieu,
                ct.MaDM,
                ct.SoTien,
                ct.NoiDung
            );

            _context.ChiTietThuChis.Add(chitiet);
            total += ct.SoTien;
        }

        // 3. Set tổng tiền (domain logic)
        phieu.SetTongTien(total);

        await _context.SaveChangesAsync();

        // 4. Map sang DTO để tránh self-reference loop
        var response = new PhieuThuChiResponse
        {
            MaPhieu = phieu.MaPhieu,
            NgayLap = phieu.NgayLap,
            LoaiPhieu = phieu.LoaiPhieu,
            MaND = phieu.MaND,
            MaDT = phieu.MaDT,
            TongTien = phieu.TongTien.Value,
            GhiChu = phieu.GhiChu.Value,
            ChiTiet = phieu.ChiTietThuChis.Select(ct => new ChiTietThuChiResponse
            {
                MaCT = ct.MaCT,
                MaDM = ct.MaDM,
                SoTien = ct.SoTien.Value,
                NoiDung = ct.NoiDung.Value
            }).ToList()
        };

        // 5. Trả DTO — không trả entity để tránh vòng lặp
        return CreatedAtAction(nameof(Get), new { id = phieu.MaPhieu }, response);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PhieuThuChiRequest request)
    {
        var phieu = await _context.PhieuThuChis
            .Include(x => x.ChiTietThuChis)
            .FirstOrDefaultAsync(x => x.MaPhieu == id);

        if (phieu == null)
            return NotFound();

        // 1. Update thông tin phiếu (Không update NgayLap)
        phieu.Update(
            request.LoaiPhieu,
            request.MaDT ?? phieu.MaDT,
            request.GhiChu ?? ""
        );

        // 2. Xóa chi tiết cũ
        if (phieu.ChiTietThuChis.Any())
        {
            _context.ChiTietThuChis.RemoveRange(phieu.ChiTietThuChis);
            phieu.ChiTietThuChis.Clear(); // tránh bị duplicate trong EF tracking
        }

        // 3. Add chi tiết mới
        decimal total = 0m;

        foreach (var ct in request.ChiTiet)
        {
            var chitiet = ChiTietThuChi.Create(
                phieu.MaPhieu,
                ct.MaDM,
                ct.SoTien,
                ct.NoiDung
            );

            _context.ChiTietThuChis.Add(chitiet);
            total += ct.SoTien;
        }

        // 4. Update tổng tiền
        phieu.SetTongTien(total);

        await _context.SaveChangesAsync();

        // 5. Map sang DTO để trả về (tránh vòng lặp)
        var response = new PhieuThuChiResponse
        {
            MaPhieu = phieu.MaPhieu,
            NgayLap = phieu.NgayLap,
            LoaiPhieu = phieu.LoaiPhieu,
            MaND = phieu.MaND,
            MaDT = phieu.MaDT,
            TongTien = phieu.TongTien.Value,
            GhiChu = phieu.GhiChu.Value,
            ChiTiet = phieu.ChiTietThuChis.Select(ct => new ChiTietThuChiResponse
            {
                MaCT = ct.MaCT,
                MaDM = ct.MaDM,
                SoTien = ct.SoTien.Value,
                NoiDung = ct.NoiDung.Value
            }).ToList()
        };

        return Ok(response);
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var phieu = await _context.PhieuThuChis
            .Include(x => x.ChiTietThuChis)
            .FirstOrDefaultAsync(x => x.MaPhieu == id);
        if (phieu == null) return NotFound();
        // remove child details first (optional if cascade delete configured)
        if (phieu.ChiTietThuChis.Any())
            _context.ChiTietThuChis.RemoveRange(phieu.ChiTietThuChis);
        _context.PhieuThuChis.Remove(phieu);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}