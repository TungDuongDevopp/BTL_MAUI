using NganSach.Domain.ValueObjects;

namespace NganSach.Domain.Entities;

    public class PhanQuyen
    {
        public int MaQuyen { get; private set; }
        public string TenQuyen { get; private set; } = null!;
        public Description MoTa { get; private set; } = null!;

        // EF Core requires private constructor
        private PhanQuyen() { }

        private PhanQuyen(string tenQuyen, Description moTa)
        {
            TenQuyen = tenQuyen;
            MoTa = moTa;
        }

        public static PhanQuyen Create(string tenQuyen, string mota)
        {
            return new PhanQuyen(tenQuyen, Description.Create(mota));
        }

        // ⭐ Quan trọng: cần Update để Controller không sửa trực tiếp entity
        public void Update(string tenQuyen, string mota)
        {
            TenQuyen = tenQuyen;
            MoTa = Description.Create(mota);
        }
    }


