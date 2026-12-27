using FluentValidation;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Models.Validation;

public class EnrollmentValidation : AbstractValidator<EnrollmentAddDto>
{
    public  EnrollmentValidation()
    {
        RuleFor(e => e.Grade).InclusiveBetween(1, 11)
            .WithMessage("Grade must be from 1 to 11");
    }
}