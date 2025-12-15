using FluentValidation;
using NganSach.Core.DTOs.HeThong;

namespace NganSach.Core.Validators
{
    public class HeThongValidator : AbstractValidator<HeThongRequest>
    {
        public HeThongValidator()
        {
            RuleFor(x => x.HanhDong)
               .NotEmpty()
               .Must(x => x.Trim().Length > 0)
               .WithMessage("Hành động không được chỉ chứa khoảng trắng.")
               .MaximumLength(100);

            RuleFor(x => x.ChiTiet)
                .MaximumLength(500);
            When(x => x.MaND.HasValue, () =>
            {
                RuleFor(x => x.MaND)
                    .GreaterThan(0)
                    .WithMessage("Mã người dùng phải lớn hơn 0.");
            });
        }
    }
}
