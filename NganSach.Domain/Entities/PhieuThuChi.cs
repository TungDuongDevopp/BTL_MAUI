using NganSach.Domain.ValueObjects;

namespace NganSach.Domain.Entities;

public class PhieuThuChi
{
    public int MaPhieu { get; private set; }
    public DateTime NgayLap { get; private set; } = DateTime.Now;
    public string LoaiPhieu { get; private set; } = null!;
    public int MaND { get;  set; }
    public int MaDT { get;  set; }
    public Money TongTien { get; private set; }
    public Description GhiChu { get; private set; }
    public NguoiDung? NguoiDung { get; private set; }
    public DoiTuong? DoiTuong { get; private set; }

    public List<ChiTietThuChi> ChiTietThuChis { get; private set; } = new();

    // Constructor đặc biệt cho EF
    private PhieuThuChi()
    {
        TongTien = Money.Create(0);
        GhiChu = Description.Create("");
    }
    private PhieuThuChi(string loai, int mand, int mdt, Description note)
    {
        LoaiPhieu = loai;
        MaND = mand;
        MaDT = mdt;
        GhiChu = note;
        TongTien = Money.Create(0);  // luôn có default
    }
    public static PhieuThuChi Create(string loai, int mand, int mdt, string note)
    {
        return new PhieuThuChi(loai, mand, mdt, Description.Create(note));
    }
    public void Update(string loai, int mdt, string note)
    {
        LoaiPhieu = loai;
        MaDT = mdt;
        GhiChu = Description.Create(note);
    }
    public void SetTongTien(decimal tien)
    {
        TongTien = Money.Create(tien);
    }
}
