using FluentValidation;
using StudentEnrollmentApp.Application.DTOs;

namespace StudentEnrollmentApp.Application.Validators
{
    public class StudentValidator : AbstractValidator<StudentDto>
    {
        public StudentValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full name is required");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid email is required");
            RuleFor(x => x.Mobile).NotEmpty().Matches(@"^\d{10}$").WithMessage("Mobile number must be 10 digits");
            RuleFor(x => x.Gender).NotEmpty().WithMessage("Gender is required");
            RuleFor(x => x.Bank).NotNull().WithMessage("Bank info is required")
                .DependentRules(() =>
                {
                    RuleFor(x => x.Bank!.PreBookingFee).GreaterThan(0).WithMessage("Pre booking fee must be > 0");
                    RuleFor(x => x.Bank!.IfscCode).NotEmpty().WithMessage("IFSC is required");
                });
        }
    }
}
