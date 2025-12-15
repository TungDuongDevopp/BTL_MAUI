namespace NganSach.Core.DTOs.ChiTietThuChi;

public class ChiTietThuChiRequest
{
    public int MaDM { get; set; }
    public decimal SoTien { get; set; }
    public string NoiDung { get; set; } = string.Empty;
}
