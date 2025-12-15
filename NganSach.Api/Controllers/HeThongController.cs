using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NganSach.Infrastructure.Persistence;


namespace NganSach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HeThongController : ControllerBase
{
    private readonly BudgetDbContext _context;

    public HeThongController(BudgetDbContext context)
    {
        _context = context;
    }

    // ============================================
    // GET ALL
    // ============================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _context.HeThongs
            .Select(x => new
            {
                x.MaLog,
                x.HanhDong,
                x.NgayGio,
                ChiTiet = x.ChiTiet.Value,
                x.MaND
            })
            .OrderByDescending(x => x.MaLog)
            .ToListAsync();

        return Ok(logs);
    }

    // ============================================
    // GET BY ID
    // ============================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _context.HeThongs
            .Where(x => x.MaLog == id)
            .Select(x => new
            {
                x.MaLog,
                x.HanhDong,
                x.NgayGio,
                ChiTiet = x.ChiTiet.Value,
                x.MaND
            })
            .FirstOrDefaultAsync();

        if (log == null)
            return NotFound("Không tìm thấy log.");

        return Ok(log);
    }
    // ============================================
    // FILTER 
    // ============================================

    [HttpGet("filter")]
    public async Task<IActionResult> Filter(
    DateTime? from,
    DateTime? to,
    int? userId,
    string? hanhDong
)
    {
        var query = _context.HeThongs.AsQueryable();

        if (from.HasValue)
            query = query.Where(x => x.NgayGio >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.NgayGio <= to.Value);

        if (userId.HasValue)
            query = query.Where(x => x.MaND == userId.Value);

        if (!string.IsNullOrWhiteSpace(hanhDong))
            query = query.Where(x => x.HanhDong.Contains(hanhDong));

        var logs = await query
            .OrderByDescending(x => x.NgayGio)
            .Select(x => new
            {
                x.MaLog,
                x.HanhDong,
                x.NgayGio,
                ChiTiet = x.ChiTiet.Value,
                x.MaND
            })
            .ToListAsync();

        return Ok(logs);
    }
}
