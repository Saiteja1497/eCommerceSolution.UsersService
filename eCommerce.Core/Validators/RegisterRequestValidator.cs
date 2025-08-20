using eCommerce.Core.DTO;
using FluentValidation;

namespace eCommerce.Core.Validators
{
    public class RegisterRequestValidator:AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator() { 
            RuleFor(x=>x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(4).WithMessage("Password must be at least 4 characters long.");
            RuleFor(x => x.PersonName)
                .NotEmpty().WithMessage("Person name is required.")
                .Length(1,50).WithMessage("Person name must be between 1 and 50 characters.");
            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Gender must be either Male or Female or Others");
        }
    }
}
