using FluentValidation;
using Users.Application.Commands;

namespace Users.Application.Validators;

public class UpdateUserProfileCommandValidator 
    : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es requerido")
            .MaximumLength(100).WithMessage("El apellido no puede exceder 100 caracteres");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithMessage("El número de teléfono no es válido");

        RuleFor(x => x.Bio)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Bio))
            .WithMessage("La biografía no puede exceder 500 caracteres");
    }
}