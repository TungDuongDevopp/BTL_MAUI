namespace NganSach.Core.DTOs.DoiTuong;

public class DoiTuongResponse
{
    public int MaDT { get; set; }
    public string TenDT { get; set; } = string.Empty;
    public string? LoaiDT { get; set; }
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
}
