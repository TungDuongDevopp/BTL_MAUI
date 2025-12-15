using FluentValidation;
using NganSach.Core.DTOs.DoiTuong;

namespace NganSach.Core.Validators
{
    public class DoiTuongValidator : AbstractValidator<DoiTuongRequest>
    {
        public DoiTuongValidator()
        {
            RuleFor(x => x.TenDT)
                .NotEmpty().WithMessage("Tên đối tượng không được để trống.")
                .Must(x => x.Trim().Length > 0)
                .WithMessage("Tên đối tượng không được chỉ chứa khoảng trắng.")
                .MaximumLength(100);

            RuleFor(x => x.LoaiDT)
                .MaximumLength(20);

            RuleFor(x => x.SoDienThoai)
                .NotEmpty().WithMessage("Số điện thoại không được để trống.")
                .MaximumLength(20)
                .Matches(@"^[0-9+\- ]{6,}$") // tránh input quá ngắn hoặc chỉ có ký tự
                .WithMessage("Số điện thoại không hợp lệ.");

            RuleFor(x => x.DiaChi)
                .NotEmpty().WithMessage("Địa chỉ không được để trống.")
                .MaximumLength(200);
        }
    }
}
