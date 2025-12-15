using FluentValidation;
using NganSach.Core.DTOs.NguoiDung;

namespace NganSach.Core.Validators
{
    public class NguoiDungValidator : AbstractValidator<NguoiDungRequest>
    {
        public NguoiDungValidator()
        {
            RuleFor(x => x.TenDangNhap)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.MatKhau)
                .NotEmpty()
                .MinimumLength(6);

            RuleFor(x => x.HoTen)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .EmailAddress()
                .MaximumLength(100);

            RuleFor(x => x.MaQuyen)
                .GreaterThan(0);
            RuleFor(x => x.TenDangNhap)
                .Matches(@"^[a-zA-Z0-9_]+$")
                .WithMessage("Tên đăng nhập chỉ được chứa chữ, số và gạch dưới.");
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email không được để trống.");
        }
    }
}
