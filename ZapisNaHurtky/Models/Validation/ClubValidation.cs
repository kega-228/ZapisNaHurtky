using FluentValidation;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Models.Validation;

public class ClubValidation : AbstractValidator<ClubDto>
{
    public ClubValidation()
    {
        RuleFor(club => club.Name).NotEmpty().WithMessage("Name is required")
            .MinimumLength(3).WithMessage("Name must be between 3 and 50 characters long")
            .MaximumLength(50).WithMessage("Name must be between 3 and 50 characters long");
        RuleFor(club => club.Category).NotEmpty().WithMessage("Category is required");
        RuleFor(club => club.DayOfWeek).IsInEnum().WithMessage("DayOfWeek is required");
        RuleFor(club => club.Capacity).NotEmpty().WithMessage("Capacity is required")
            .GreaterThan(0).WithMessage("Capacity must be greater than 0")
            .LessThan(31).WithMessage("Capacity must be less than 30");
    }
}