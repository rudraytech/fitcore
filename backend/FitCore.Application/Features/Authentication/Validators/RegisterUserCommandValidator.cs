using FitCore.Application.Features.Authentication.Commands;
using FluentValidation;

namespace FitCore.Application.Features.Authentication.Validators
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .MaximumLength(128);

            RuleFor(x => x.Role)
                .Must(role => new[]
                {
                "Receptionist",
                "Trainer",
                "Member",
                "Accountant"
                }.Contains(role, StringComparer.OrdinalIgnoreCase))
                .WithMessage("This role cannot be assigned by a Gym Admin.");

            RuleFor(x => x.GymId).NotEmpty();
            RuleFor(x => x.BranchId).NotEmpty();
        }
    }
}
