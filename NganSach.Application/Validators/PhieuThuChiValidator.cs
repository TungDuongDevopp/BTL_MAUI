using FluentValidation;
using NganSach.Core.DTOs.PhieuThuChi;

namespace NganSach.Core.Validators
{
    public class PhieuThuChiValidator : AbstractValidator<PhieuThuChiRequest>
    {
        public PhieuThuChiValidator()
        {
            RuleFor(x => x.NgayLap)
                .LessThanOrEqualTo(DateTime.Now);

            RuleFor(x => x.LoaiPhieu)
                .NotEmpty()
                .Must(x => x == "THU" || x == "CHI")
                .WithMessage("Loại phiếu phải là THU hoặc CHI.");

            RuleFor(x => x.MaND)
                .GreaterThan(0);

            RuleFor(x => x.GhiChu)
                .MaximumLength(200);

            RuleFor(x => x.ChiTiet)
                .NotEmpty()
                .WithMessage("Phiếu phải có ít nhất 1 chi tiết.");

            RuleForEach(x => x.ChiTiet)
                .SetValidator(new ChiTietThuChiValidator());
        }
    }
}
