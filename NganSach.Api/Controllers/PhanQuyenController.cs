using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NganSach.Infrastructure.Persistence;



namespace NganSach.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PhanQuyenController : ControllerBase
{
    private readonly BudgetDbContext _context;

    public PhanQuyenController(BudgetDbContext context)
    {
        _context = context;
    }

    // GET: api/PhanQuyen
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.PhanQuyens.ToListAsync();
        return Ok(data);
    }

    // GET: api/PhanQuyen/
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var pq = await _context.PhanQuyens.FindAsync(id);

        if (pq == null) return NotFound();

        return Ok(pq);
    }
    // Set quyền
    [HttpPut("SetQuyen")]
    public async Task<IActionResult> SetQuyen(int userId, int maQuyen)
    {
        var user = await _context.NguoiDungs.FindAsync(userId);
        if (user == null) return NotFound();

        var quyen = await _context.PhanQuyens.FindAsync(maQuyen);
        if (quyen == null) return BadRequest("Quyền không tồn tại");

        user.SetMaQuyen(maQuyen);

        await _context.SaveChangesAsync();

        return Ok(new { Success = true, Message = "Cập nhật quyền thành công" });
    }

}