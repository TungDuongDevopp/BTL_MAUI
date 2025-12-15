namespace NganSach.Core.DTOs.DanhMucThuChi;

public class DanhMucThuChiResponse
{
    public int MaDM { get; set; }
    public string TenDanhMuc { get; set; } = string.Empty;
    public string Loai { get; set; } = string.Empty;
    public string? MoTa { get; set; }
}
