using NganSach.Core.DTOs.ChiTietThuChi;

namespace NganSach.Core.DTOs.PhieuThuChi;

public class PhieuThuChiRequest
{
    public DateTime NgayLap { get; set; }
    public string LoaiPhieu { get; set; } = string.Empty;
    public int MaND { get; set; }
    public int? MaDT { get; set; }
    public string? GhiChu { get; set; }
    public List<ChiTietThuChiRequest> ChiTiet { get; set; } = new();
}
