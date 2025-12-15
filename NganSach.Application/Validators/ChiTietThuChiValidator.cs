using FluentValidation;
using NganSach.Core.DTOs.ChiTietThuChi;

namespace NganSach.Core.Validators
{
    public class ChiTietThuChiValidator : AbstractValidator<ChiTietThuChiRequest>
    {
        public ChiTietThuChiValidator()
        {
            RuleFor(x => x.MaDM)
                .GreaterThan(0);

            RuleFor(x => x.SoTien)
                .GreaterThan(0);

            RuleFor(x => x.NoiDung)
                .NotEmpty()
                .MaximumLength(200);
            RuleFor(x => x.NoiDung)
                .NotEmpty()
                .MaximumLength(200)
                .Must(x => x.Trim().Length > 0)
                .WithMessage("Nội dung không được chỉ chứa khoảng trắng.");

        }
    }
}
