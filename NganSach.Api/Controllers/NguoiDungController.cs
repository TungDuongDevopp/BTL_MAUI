using Microsoft.AspNetCore.Mvc;
using NganSach.Domain.Entities;
using NganSach.Core.DTOs.NguoiDung;
using NganSach.Core.Interfaces.Repositories;


namespace NganSach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NguoiDungController : ControllerBase
{
    private readonly INguoiDungRepository _repo;

    public NguoiDungController(INguoiDungRepository repo)
    {
        _repo = repo;
    }

    // ======================
    // GET ALL
    // ======================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _repo.GetAllAsync();

        var result = users.Select(u => new NguoiDungResponse
        {
            MaND = u.MaND,
            TenDangNhap = u.TenDangNhap,
            HoTen = u.HoTen.Value,
            Email = u.Email.Value,
            MaQuyen = u.MaQuyen,
            TrangThai = (short)(u.TrangThai ? 1 : 0)
        });

        return Ok(result);
    }

    // ======================
    // GET BY ID
    // ======================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound("Không tìm thấy người dùng.");

        return Ok(new NguoiDungResponse
        {
            MaND = user.MaND,
            TenDangNhap = user.TenDangNhap,
            HoTen = user.HoTen.Value,
            Email = user.Email.Value,
            MaQuyen = user.MaQuyen,
            TrangThai = (short)(user.TrangThai ? 1 : 0)
        });
    }

    // ======================
    // CREATE
    // ======================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NguoiDungRequest req)
    {
        var existed = await _repo.GetByUsernameAsync(req.TenDangNhap);
        if (existed != null)
            return BadRequest("Tên đăng nhập đã tồn tại!");

        var user = NguoiDung.Create(
            req.TenDangNhap,
            req.MatKhau,
            req.HoTen,
            req.Email,
            req.MaQuyen
        );

        await _repo.AddAsync(user);

        return Ok(new { Message = "Tạo người dùng thành công!", user.MaND });
    }

    // ======================
    // UPDATE
    // ======================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, NguoiDungUpdateRequest req)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        user.Update(req.HoTen, req.Email, req.MaQuyen);

        await _repo.UpdateAsync(user);

        return Ok(new { Success = true, Message = "Cập nhật thành công" });
    }

    // ======================
    // CHANGE PASSWORD
    // ======================
    [HttpPut("{id}/doimatkhau")]
    public async Task<IActionResult> ChangePassword(int id, ChangePasswordRequest req)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        user.SetMatKhau(req.NewPassword);

        await _repo.UpdateAsync(user);

        return Ok("Đổi mật khẩu thành công!");
    }

    // ======================
    // KHÓA / MỞ
    // ======================
    [HttpPut("{id}/trangthai")]
    public async Task<IActionResult> SetStatus(int id, SetStatusRequest req)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        user.SetTrangThai(req.Active);

        await _repo.UpdateAsync(user);

        return Ok(req.Active ? "Mở khóa thành công!" : "Khóa thành công!");
    }

    // ======================
    // DELETE
    // ======================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        await _repo.DeleteAsync(id);

        return Ok("Xóa người dùng thành công!");
    }
}