using NganSach.Domain.ValueObjects;
namespace NganSach.Domain.Entities;

public class HeThong
{
    public int MaLog { get; private set; }
    public int? MaND { get; private set; }   // <-- CHO NULL
    public string HanhDong { get; private set; } = null!;
    public DateTime NgayGio { get; private set; }
    public Description ChiTiet { get; private set; } = null!;

    public NguoiDung? NguoiDung { get; private set; }

    public HeThong() { }

    private HeThong(int? mand, string hanhdong, Description chitiet)
    {
        MaND = mand;
        HanhDong = hanhdong;
        ChiTiet = chitiet;
    }

    public static HeThong Create(int? mand, string hanhdong, string chitiet)
    {
        return new HeThong(mand, hanhdong, Description.Create(chitiet))
        {
            NgayGio = DateTime.Now
        };
    }
}
