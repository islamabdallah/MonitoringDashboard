using FluentValidation;

namespace Application.Features.Servers.Commands;

public class UpdateServerValidator : AbstractValidator<UpdateServerCommand>
{
    public UpdateServerValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Host).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Port).InclusiveBetween(1, 65535);
    }
}
