using Microsoft.EntityFrameworkCore;
using NganSach.Domain.Entities;
using NganSach.Domain.ValueObjects;


namespace NganSach.Infrastructure.Persistence
{
    public class BudgetDbContext : DbContext
    {
        public BudgetDbContext(DbContextOptions<BudgetDbContext> options)
            : base(options)
        {
        }
       

        // DbSet (7 bảng)
        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<HeThong> HeThongs { get; set; }
        public DbSet<DanhMucThuChi> DanhMucThuChis { get; set; }
        public DbSet<DoiTuong> DoiTuongs { get; set; }
        public DbSet<PhieuThuChi> PhieuThuChis { get; set; }
        public DbSet<ChiTietThuChi> ChiTietThuChis { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // VALUE OBJECT CONFIG
            // Address
            modelBuilder.Entity<DoiTuong>()
                .Property(x => x.DiaChi)
                .HasConversion(
                    v => v.Value,
                    v => Address.Create(v)
                )
                .HasMaxLength(200);

            // Email
            modelBuilder.Entity<NguoiDung>()
                .Property(x => x.Email)
                .HasConversion(
                    v => v.Value,
                    v => Email.Create(v)
                )
                .HasMaxLength(100);

            // FullName
            modelBuilder.Entity<NguoiDung>()
                .Property(x => x.HoTen)
                .HasConversion(
                    v => v.Value,
                    v => FullName.Create(v)
                )
                .HasMaxLength(100);

            // Password
            modelBuilder.Entity<NguoiDung>()
                .Property(x => x.MatKhau)
                .HasConversion(
                    v => v.Value,
                    v => Password.Create(v)
                )
                .HasMaxLength(100);

            // Description mapping (PERR-ENTITY MAPPING)
            modelBuilder.Entity<HeThong>()
                .Property(x => x.ChiTiet)
                .HasConversion(
                    v => v.Value ?? "",
                    v => Description.Create(v)
                )
                .HasMaxLength(500);

            // BẢNG PHÂN QUYỀN
            modelBuilder.Entity<PhanQuyen>(entity =>
            {
                entity.ToTable("PhanQuyen");
                entity.HasKey(x => x.MaQuyen);
                entity.Property(x => x.TenQuyen).HasMaxLength(50);
                entity.Property(x => x.MoTa)
                    .HasConversion(
                        v => v.Value ?? "",
                        v => Description.Create(v)
                    )
                    .HasMaxLength(200);
            });

            // BẢNG NGƯỜI DÙNG
            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.ToTable("NguoiDung");
                entity.HasKey(x => x.MaND);
                entity.Property(x => x.TenDangNhap).HasMaxLength(50);
                entity.HasOne(x => x.PhanQuyen)
                      .WithMany()
                      .HasForeignKey(x => x.MaQuyen)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // HỆ THỐNG (LOG)
            modelBuilder.Entity<HeThong>(entity =>
            {
                entity.ToTable("HeThong");
                entity.HasKey(x => x.MaLog);

                entity.Property(x => x.HanhDong)
                      .HasMaxLength(100);

                entity.Property(x => x.MaND)
                      .IsRequired(false);

                entity.HasOne(x => x.NguoiDung)
                      .WithMany()
                      .HasForeignKey(x => x.MaND)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // DANH MỤC THU CHI
            modelBuilder.Entity<DanhMucThuChi>(entity =>
            {
                entity.ToTable("DanhMucThuChi");
                entity.HasKey(x => x.MaDM);
                modelBuilder.Entity<DanhMucThuChi>()
                .Property(x => x.MoTa)
                .HasConversion(
                    v => v.Value ?? "",
                    v => Description.Create(v)
                )
                 .HasMaxLength(200);
                entity.Property(x => x.TenDanhMuc).HasMaxLength(100);
                entity.Property(x => x.Loai).HasMaxLength(10);
            });

            // ĐỐI TƯỢNG
            modelBuilder.Entity<DoiTuong>(entity =>
            {
                entity.ToTable("DoiTuong");
                entity.HasKey(x => x.MaDT);
                entity.Property(x => x.TenDT).HasMaxLength(100);
                entity.Property(x => x.LoaiDT).HasMaxLength(20);
                entity.Property(x => x.SoDienThoai).HasMaxLength(20);
            });

            
            // PHIEU THU CHI
            modelBuilder.Entity<PhieuThuChi>(entity =>
            {
                entity.ToTable("PhieuThuChi");
                entity.HasKey(x => x.MaPhieu);

                // Map column for FK property explicitly
                entity.Property(x => x.MaDT).HasColumnName("MaDT");
                entity.Property(x => x.MaND).HasColumnName("MaND");
                entity.Property(x => x.LoaiPhieu).HasMaxLength(10).HasColumnName("LoaiPhieu");

                // Map FKs explicitly (use string overload as extra-safety)
                entity.HasOne(x => x.DoiTuong)
               .WithMany(d => d.PhieuThuChis)
               .HasForeignKey(x => x.MaDT)
               .HasConstraintName("FK_PhieuThuChi_DoiTuong_MaDT")
               .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(x => x.NguoiDung)
                      .WithMany()
                      .HasForeignKey(nameof(PhieuThuChi.MaND))
                      .HasConstraintName("FK_PhieuThuChi_NguoiDung_MaND")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.ChiTietThuChis)
                      .WithOne(p => p.PhieuThuChi)
                      .HasForeignKey(p => p.MaPhieu)
                      .HasConstraintName("FK_ChiTietThuChi_PhieuThuChi_MaPhieu")
                      .OnDelete(DeleteBehavior.Cascade);

                // Owned types last (safer if FKs set first)
                entity.OwnsOne(x => x.TongTien, money =>
                {
                    money.Property(p => p.Value)
                         .HasColumnName("TongTien")
                         .HasPrecision(18, 2);
                });

                entity.OwnsOne(x => x.GhiChu, note =>
                {
                    note.Property(p => p.Value)
                        .HasColumnName("GhiChu")
                        .HasMaxLength(200);
                });
            });

            // CHI TIET THU CHI
            modelBuilder.Entity<ChiTietThuChi>(entity =>
            {
                entity.ToTable("ChiTietThuChi");
                entity.HasKey(x => x.MaCT);

                entity.Property(x => x.MaPhieu).HasColumnName("MaPhieu");
                entity.Property(x => x.MaDM).HasColumnName("MaDM");

                entity.HasOne(x => x.PhieuThuChi)
                      .WithMany(p => p.ChiTietThuChis)
                      .HasForeignKey(nameof(ChiTietThuChi.MaPhieu))
                      .HasConstraintName("FK_ChiTietThuChi_PhieuThuChi_MaPhieu")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.DanhMucThuChi)
                .WithMany(d => d.ChiTietThuChis)
                .HasForeignKey(x => x.MaDM)
                .HasConstraintName("FK_ChiTietThuChi_DanhMucThuChi_MaDM")
                .OnDelete(DeleteBehavior.Restrict);

                entity.OwnsOne(x => x.SoTien, money =>
                {
                    money.Property(p => p.Value)
                         .HasColumnName("SoTien")
                         .HasPrecision(18, 2);
                });

                entity.OwnsOne(x => x.NoiDung, note =>
                {
                    note.Property(p => p.Value)
                        .HasColumnName("NoiDung")
                        .HasMaxLength(200);
                });
            });

        }
    }
}
