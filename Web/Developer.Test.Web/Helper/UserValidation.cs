using Developer.Test.Web.Models;
using FluentValidation;

namespace Developer.Test.Web.Helper
{
    //fluent validation, this will perform the neccessary validation when submitting the form or request
    // for mudblazor the function extension source https://mudblazor.com/components/form#using-fluent-validation
    public class UserValidation : AbstractValidator<User>
    {
        public UserValidation()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname is required");
            RuleFor(x => x.CellPhoneNumber).NotEmpty().WithMessage("Cellphone is required")
                .Length(10).WithMessage("Cellphone number must be exactly 10 digits")
                .Matches(@"^\d+$").WithMessage("Cellphone number must contain digits only");

        }

        public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
        {
            var result = await ValidateAsync(ValidationContext<User>.CreateWithOptions((User)model, x => x.IncludeProperties(propertyName)));
            if (result.IsValid)
                return Array.Empty<string>();
            return result.Errors.Select(e => e.ErrorMessage);
        };
    }
}
