using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NganSach.Domain.ValueObjects;
namespace NganSach.Domain.Entities
{
    public class ChiTietThuChi
    {
        public int MaCT { get; private set; }
        public int MaPhieu { get;  set; }
        public int MaDM { get;  set; }

        public Money SoTien { get; private set; }
        public Description NoiDung { get; private set; }

        public PhieuThuChi? PhieuThuChi { get; private set; }
        public DanhMucThuChi? DanhMucThuChi { get; private set; }

        // ✔ EF bắt buộc phải có default ValueObject
        private ChiTietThuChi()
        {
            SoTien = Money.Create(0);
            NoiDung = Description.Create("");
        }

        private ChiTietThuChi(int maphieu, int madm, Money tien, Description nd)
        {
            MaPhieu = maphieu;
            MaDM = madm;
            SoTien = tien;
            NoiDung = nd;
        }

        public static ChiTietThuChi Create(int maphieu, int madm, decimal tien, string nd)
        {
            return new ChiTietThuChi(
                maphieu,
                madm,
                Money.Create(tien),
                Description.Create(nd)
            );
        }

        public void Update(decimal tien, string nd)
        {
            SoTien = Money.Create(tien);
            NoiDung = Description.Create(nd);
        }
    }
}