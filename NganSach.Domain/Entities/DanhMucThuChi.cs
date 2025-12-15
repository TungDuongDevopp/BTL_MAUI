using NganSach.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.Entities;

public class DanhMucThuChi
{
    public int MaDM { get; private set; }
    public string TenDanhMuc { get; private set; } = null!;
    public string Loai { get; private set; } = null!; // Thu/Chi
    public Description MoTa { get; private set; } = null!;

    public List<ChiTietThuChi> ChiTietThuChis { get; private set; } = new();

    private DanhMucThuChi() { }

    private DanhMucThuChi(string ten, string loai, Description mota)
    {
        TenDanhMuc = ten;
        Loai = loai;
        MoTa = mota;
    }

    public static DanhMucThuChi Create(string ten, string loai, string mota)
    {
        return new DanhMucThuChi(ten, loai, Description.Create(mota));
    }

    public void Update(string ten, string loai, string mota)
    {
        TenDanhMuc = ten;
        Loai = loai;
        MoTa = Description.Create(mota);
    }
}

