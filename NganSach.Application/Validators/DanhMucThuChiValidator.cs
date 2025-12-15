using FluentValidation;
using NganSach.Core.DTOs.DanhMucThuChi;

namespace NganSach.Core.Validators
{
    public class DanhMucThuChiValidator : AbstractValidator<DanhMucThuChiRequest>
    {
        public DanhMucThuChiValidator()
        {
            RuleFor(x => x.TenDanhMuc)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Loai)
                 .NotEmpty()
                 .Must(x => x.ToUpper() == "THU" || x.ToUpper() == "CHI")
                 .WithMessage("Loại phải là THU hoặc CHI.");
            RuleFor(x => x.TenDanhMuc)
                .NotEmpty()
                .MaximumLength(100)
                .Must(x => x.Trim().Length > 0)
                .WithMessage("Tên danh mục không được chỉ chứa khoảng trắng.");
            RuleFor(x => x.MoTa)
                .MaximumLength(200);
        }
    }
}
