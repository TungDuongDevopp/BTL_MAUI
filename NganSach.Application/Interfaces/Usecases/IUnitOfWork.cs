using NganSach.Core.Interfaces.Repositories;

namespace NganSach.Core.Interfaces.Usecases
{
    public interface IUnitOfWork : IDisposable
    {
        IPhieuThuChiRepository PhieuThuChi { get; }
        IChiTietThuChiRepository ChiTietThuChi { get; }
        INguoiDungRepository NguoiDung { get; }
        IHeThongRepository HeThong { get; }
        IDanhMucThuChiRepository DanhMucThuChi { get; }
        IPhanQuyenRepository PhanQuyen { get; }
        IDoiTuongRepository DoiTuong { get; }

        Task<int> SaveChangesAsync();
    }
}
