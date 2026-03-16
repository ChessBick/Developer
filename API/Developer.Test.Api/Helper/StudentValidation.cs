using Developer.Test.Api.Models;
using FluentValidation;

namespace Developer.Test.Api.Helper
{
    public class StudentValidation : AbstractValidator<Student>
    {
        public StudentValidation()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname is required.");
            RuleFor(x => x.IdNumber).NotEmpty().WithMessage("IdNumber is required.")
               .GreaterThan(0).WithMessage("IdNumber must be greater than 0.")
               .Must(id => id.ToString().Length == 13).WithMessage("IdNumber must be a valid South African ID number with 13 digits.");
            RuleFor(x => x.CellPhoneNumber).NotEmpty().WithMessage("CellPhoneNumber is required.")
                .Matches(@"^\d{10}$").WithMessage("CellPhoneNumber must be a valid South African cell phone number with 10 digits.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email must be a valid email address.");
        }
    }
}
