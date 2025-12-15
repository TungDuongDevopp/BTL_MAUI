using AutoMapper;
using NganSach.Core.DTOs.ChiTietThuChi;
using NganSach.Core.DTOs.DanhMucThuChi;
using NganSach.Core.DTOs.DoiTuong;
using NganSach.Core.DTOs.NguoiDung;
using NganSach.Core.DTOs.PhanQuyen;
using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.Domain.Entities;
using NganSach.Domain.ValueObjects;
namespace NganSach.Api.Mappings
{
        public class MappingProfile : Profile
        {
            public MappingProfile()
            {
                // NGƯỜI DÙNG
                CreateMap<NguoiDungRequest, NguoiDung>()
                    .ForMember(d => d.HoTen, opt => opt.MapFrom(src => FullName.Create(src.HoTen)))
                    .ForMember(d => d.Email, opt => opt.MapFrom(src => Email.Create(src.Email)))
                    .ForMember(d => d.MatKhau, opt => opt.MapFrom(src => Password.Create(src.MatKhau).Value));
                CreateMap<NguoiDung, NguoiDungResponse>()
                    .ForMember(d => d.HoTen, opt => opt.MapFrom(src => src.HoTen.Value))
                    .ForMember(d => d.Email, opt => opt.MapFrom(src => src.Email.Value));

                // PHÂN QUYỀN
                CreateMap<PhanQuyenRequest, PhanQuyen>();
                CreateMap<PhanQuyen, PhanQuyenResponse>();

                // ĐỐI TƯỢNG
                CreateMap<DoiTuongRequest, DoiTuong>()
                    .ForMember(d => d.SoDienThoai, opt => opt.MapFrom(src => PhoneNumber.Create(src.SoDienThoai)))
                    .ForMember(d => d.DiaChi, opt => opt.MapFrom(src => Address.Create(src.DiaChi)));
                CreateMap<DoiTuong, DoiTuongResponse>()
                    .ForMember(d => d.SoDienThoai, opt => opt.MapFrom(src => src.SoDienThoai))
                    .ForMember(d => d.DiaChi, opt => opt.MapFrom(src => src.DiaChi.Value));

                // DANH MỤC THU CHI
                CreateMap<DanhMucThuChiRequest, DanhMucThuChi>();
                CreateMap<DanhMucThuChi, DanhMucThuChiResponse>();

                // PHIẾU THU CHI
                CreateMap<PhieuThuChiRequest, PhieuThuChi>()
                    .ForMember(d => d.GhiChu, opt => opt.MapFrom(src => Description.Create(src.GhiChu)));
                CreateMap<PhieuThuChi, PhieuThuChiResponse>()
                    .ForMember(d => d.GhiChu, opt => opt.MapFrom(src => src.GhiChu.Value))
                    .ForMember(d => d.TongTien, opt => opt.MapFrom(src => src.TongTien.Value));

                // CHI TIẾT THU CHI
                CreateMap<ChiTietThuChiRequest, ChiTietThuChi>()
                    .ForMember(d => d.SoTien, opt => opt.MapFrom(src => Money.Create(src.SoTien)))
                    .ForMember(d => d.NoiDung, opt => opt.MapFrom(src => Description.Create(src.NoiDung)));
                CreateMap<ChiTietThuChi, ChiTietThuChiResponse>()
                    .ForMember(d => d.SoTien, opt => opt.MapFrom(src => src.SoTien.Value))
                    .ForMember(d => d.NoiDung, opt => opt.MapFrom(src => src.NoiDung.Value));
            }
        }
    }


