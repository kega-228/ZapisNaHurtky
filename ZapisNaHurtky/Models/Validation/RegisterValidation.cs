using FluentValidation;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Models.Validation;

public class RegisterValidation : AbstractValidator<RegisterDto>
{
    public RegisterValidation()
    {
        RuleFor(r => r.Email).NotEmpty().EmailAddress();
        RuleFor(r => r.Password).NotEmpty().MinimumLength(4);
        RuleFor(r => r.StudentName).NotEmpty().WithMessage("Student name is required")
            .MinimumLength(2).WithMessage("StudentName must be at least 2 characters long")
            .MaximumLength(50).WithMessage("StudentName must not exceed 50 characters");
    }
}