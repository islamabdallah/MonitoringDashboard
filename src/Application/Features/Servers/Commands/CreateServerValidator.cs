using FluentValidation;

namespace Application.Features.Servers.Commands;

public class CreateServerValidator : AbstractValidator<CreateServerCommand>
{
    public CreateServerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("Server name is required and cannot exceed 200 characters.");
        RuleFor(x => x.Host).NotEmpty().MaximumLength(500).WithMessage("Host is required.");
        RuleFor(x => x.Port).InclusiveBetween(1, 65535).WithMessage("Port must be between 1 and 65535.");
        RuleFor(x => x.Environment).MaximumLength(100).When(x => x.Environment != null);
    }
}
