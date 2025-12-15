using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NganSach.Infrastructure.Persistence;
using NganSach.Infrastructure.Repositories;
using NganSach.Infrastructure.Settings;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;
using NganSach.Core.Services;


namespace NganSach.Infrastructure       // <-- ĐÚNG
{
    public static class InfrastructureInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var dbSettings = new DatabaseSettings();
            configuration.GetSection("DatabaseSettings").Bind(dbSettings);

            services.AddSingleton(dbSettings);

            services.AddDbContext<BudgetDbContext>(options =>
            {
                options.UseSqlServer(dbSettings.ConnectionString,
                    sql => sql.CommandTimeout(dbSettings.CommandTimeout));

                if (dbSettings.EnableSensitiveLogging)
                    options.EnableSensitiveDataLogging();
            });

            // Repository
            services.AddScoped<IDoiTuongRepository, DoiTuongRepository>();
            services.AddScoped<INguoiDungRepository, NguoiDungRepository>();
            services.AddScoped<IPhanQuyenRepository, PhanQuyenRepository>();
            services.AddScoped<IHeThongRepository, HeThongRepository>();
            services.AddScoped<IDanhMucThuChiRepository, DanhMucThuChiRepository>();
            services.AddScoped<IPhieuThuChiRepository, PhieuThuChiRepository>();
            services.AddScoped<IChiTietThuChiRepository, ChiTietThuChiRepository>();

            // Service
            services.AddScoped<IDoiTuongService, DoiTuongService>();
            services.AddScoped<INguoiDungService, NguoiDungService>();
            services.AddScoped<IPhanQuyenService, PhanQuyenService>();
            services.AddScoped<IHeThongService, HeThongService>();
            services.AddScoped<IDanhMucThuChiService, DanhMucThuChiService>();
            services.AddScoped<IPhieuThuChiService, PhieuThuChiService>();
            services.AddScoped<IChiTietThuChiService, ChiTietThuChiService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }

}
