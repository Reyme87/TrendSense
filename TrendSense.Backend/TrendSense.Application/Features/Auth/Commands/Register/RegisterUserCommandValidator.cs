using FluentValidation;

namespace TrendSense.Application.Features.Auth.Commands.Register
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator() 
        {
            RuleFor(x => x.UserName)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(100);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required.")
                .Matches("[A-Z]")
                .WithMessage("Password must contain at least one uppercase letter (A-Z).")
                .MinimumLength(6)
                .MaximumLength(50)
                .WithMessage("Password must be at least 6 characters long but no more than 50.");
        }
    }
}
