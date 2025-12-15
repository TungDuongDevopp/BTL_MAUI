using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;
using NganSach.Infrastructure.Persistence;

namespace NganSach.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BudgetDbContext _context;

        public UnitOfWork(
            BudgetDbContext context,
            IPhieuThuChiRepository phieuThuChi,
            IChiTietThuChiRepository chiTietThuChi,
            INguoiDungRepository nguoiDung,
            IHeThongRepository heThong,
            IDanhMucThuChiRepository danhMucThuChi,
            IPhanQuyenRepository phanQuyen,
            IDoiTuongRepository doiTuong
        )
        {
            _context = context;

            PhieuThuChi = phieuThuChi;
            ChiTietThuChi = chiTietThuChi;
            NguoiDung = nguoiDung;
            HeThong = heThong;
            DanhMucThuChi = danhMucThuChi;
            PhanQuyen = phanQuyen;
            DoiTuong = doiTuong;
        }

        public IPhieuThuChiRepository PhieuThuChi { get; }
        public IChiTietThuChiRepository ChiTietThuChi { get; }
        public INguoiDungRepository NguoiDung { get; }
        public IHeThongRepository HeThong { get; }
        public IDanhMucThuChiRepository DanhMucThuChi { get; }
        public IPhanQuyenRepository PhanQuyen { get; }
        public IDoiTuongRepository DoiTuong { get; }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}
