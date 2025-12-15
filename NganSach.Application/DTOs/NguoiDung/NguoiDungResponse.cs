namespace NganSach.Core.DTOs.NguoiDung;

public class NguoiDungResponse
{
    public int MaND { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int MaQuyen { get; set; }
    public short TrangThai { get; set; }
}
