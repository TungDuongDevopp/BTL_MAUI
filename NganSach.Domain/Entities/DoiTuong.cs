using NganSach.Domain.ValueObjects;

namespace NganSach.Domain.Entities;

public class DoiTuong
{
    public int MaDT { get; private set; }
    public string TenDT { get; private set; } = null!;
    public string? LoaiDT { get; private set; }
    public string? SoDienThoai { get; private set; }
    public Address DiaChi { get; private set; } = null!;

    public List<PhieuThuChi> PhieuThuChis { get; private set; } = new();

    private DoiTuong() { }

    private DoiTuong(string ten, string? loai, string? sdt, Address diachi)
    {
        TenDT = ten;
        LoaiDT = loai;
        SoDienThoai = sdt;
        DiaChi = diachi;
    }

    public static DoiTuong Create(string ten, string? loai, string? sdt, string diachi)
    {
        return new DoiTuong(ten, loai, sdt, Address.Create(diachi));
    }

    public void Update(string ten, string? loai, string? sdt, string diachi)
    {
        TenDT = ten;
        LoaiDT = loai;
        SoDienThoai = sdt;
        DiaChi = Address.Create(diachi);
    }
}
