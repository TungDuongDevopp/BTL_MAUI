using NganSach.Core.DTOs.ChiTietThuChi;

namespace NganSach.Core.DTOs.PhieuThuChi;

public class PhieuThuChiResponse
{
    public int MaPhieu { get; set; }
    public DateTime NgayLap { get; set; }
    public string LoaiPhieu { get; set; } = string.Empty;  
    public int MaND { get; set; }
    public int? MaDT { get; set; }
    public decimal TongTien { get; set; }
    public string? GhiChu { get; set; }
 
    public List<ChiTietThuChiResponse> ChiTiet { get; set; } = new();
}
