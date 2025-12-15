using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NganSach.Core.DTOs.DoiTuong;
using NganSach.Domain.Entities;
using NganSach.Infrastructure.Persistence;

namespace NganSach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoiTuongController : ControllerBase
{
    private readonly BudgetDbContext _context;

    public DoiTuongController(BudgetDbContext context)
    {
        _context = context;
    }

    // ============================================
    // GET ALL
    // ============================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.DoiTuongs
            .Select(x => new
            {
                x.MaDT,
                x.TenDT,
                x.LoaiDT,
                x.SoDienThoai,
                DiaChi = x.DiaChi.Value
            })
            .ToListAsync();

        return Ok(data);
    }

    // ============================================
    // GET BY ID
    // ============================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var dt = await _context.DoiTuongs
            .Where(x => x.MaDT == id)
            .Select(x => new
            {
                x.MaDT,
                x.TenDT,
                x.LoaiDT,
                x.SoDienThoai,
                DiaChi = x.DiaChi.Value
            })
            .FirstOrDefaultAsync();

        if (dt == null)
            return NotFound("Không tìm thấy đối tượng.");

        return Ok(dt);
    }

    // ============================================
    // CREATE
    // ============================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DoiTuongRequest req)
    {
        var dt = DoiTuong.Create(
            req.TenDT,
            req.LoaiDT,
            req.SoDienThoai,
            req.DiaChi
        );

        _context.DoiTuongs.Add(dt);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Tạo đối tượng thành công!", dt.MaDT });
    }

    // ============================================
    // UPDATE
    // ============================================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DoiTuongRequest req)
    {
        var dt = await _context.DoiTuongs.FindAsync(id);
        if (dt == null)
            return NotFound("Không tìm thấy đối tượng.");

        dt.Update(
            req.TenDT,
            req.LoaiDT,
            req.SoDienThoai,
            req.DiaChi
        );

        await _context.SaveChangesAsync();

        return Ok("Cập nhật thành công!");
    }

    // ============================================
    // DELETE
    // ============================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dt = await _context.DoiTuongs.FindAsync(id);
        if (dt == null)
            return NotFound("Không tìm thấy đối tượng.");

        _context.DoiTuongs.Remove(dt);
        await _context.SaveChangesAsync();

        return Ok("Xoá thành công!");
    }
}
