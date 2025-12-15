using Microsoft.AspNetCore.Mvc;
using NganSach.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NganSach.Infrastructure.Persistence;
using NganSach.Core.DTOs.DanhMucThuChi;
namespace NganSach.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DanhMucThuChiController : ControllerBase
{
    private readonly BudgetDbContext _context;

    public DanhMucThuChiController(BudgetDbContext context)
    {
        _context = context;
    }

    // GET: api/DanhMucThuChi
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var item = await _context.DanhMucThuChis
            .Select(x => new
            {
                x.MaDM,
                x.TenDanhMuc,
                x.Loai,
                MoTa = x.MoTa.Value
            })
            .ToListAsync();

        return Ok(item);
    }

    // GET: api/DanhMucThuChi/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _context.DanhMucThuChis
            .Where(x => x.MaDM == id)
            .Select(x => new
            {
                x.MaDM,
                x.TenDanhMuc,
                x.Loai,
                MoTa = x.MoTa.Value
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/DanhMucThuChi
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DanhMucThuChiRequest req)
    {
        var entity = DanhMucThuChi.Create(
            req.TenDanhMuc,
            req.Loai,
            req.MoTa ?? ""
        );

        _context.DanhMucThuChis.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Tạo danh mục thành công!", entity.MaDM });
    }

    // PUT: api/DanhMucThuChi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DanhMucThuChiRequest req)
    {
        var entity = await _context.DanhMucThuChis.FindAsync(id);
        if (entity == null)
            return NotFound();

        entity.Update(
            req.TenDanhMuc,
            req.Loai,
            req.MoTa ?? ""
        );

        await _context.SaveChangesAsync();
        return Ok(new { Success = true, Message = "Cập nhật thành công" });
    }

    // DELETE: api/DanhMucThuChi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.DanhMucThuChis.FindAsync(id);
        if (entity == null)
            return NotFound("Danh mục không tồn tại!");

        // Kiểm tra xem danh mục có đang được sử dụng không
        bool isReferenced = _context.ChiTietThuChis.Any(c => c.MaDM == id);

        if (isReferenced)
            return BadRequest("Danh mục đang được sử dụng trong Thu/Chi. Không thể xóa!");

        _context.DanhMucThuChis.Remove(entity);
        await _context.SaveChangesAsync();

        return Ok("Xóa danh mục thành công!");
    }

}


