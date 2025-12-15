using FluentValidation;
using NganSach.Core.DTOs.PhanQuyen;

namespace NganSach.Core.Validators
{
    public class PhanQuyenValidator : AbstractValidator<PhanQuyenRequest>
    {
        public PhanQuyenValidator()
        {
            RuleFor(x => x.TenQuyen)
                .NotEmpty().WithMessage("Tên quyền không được để trống.")
                .MaximumLength(50);

            RuleFor(x => x.MoTa)
                .MaximumLength(200);
        }
    }
}
