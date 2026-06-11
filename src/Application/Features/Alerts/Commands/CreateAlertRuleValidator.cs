using FluentValidation;

namespace Application.Features.Alerts.Commands;

public class CreateAlertRuleValidator : AbstractValidator<CreateAlertRuleCommand>
{
    public CreateAlertRuleValidator()
    {
        RuleFor(x => x.ServerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ThresholdValue).GreaterThan(0).WithMessage("Threshold must be greater than 0.");
        RuleFor(x => x.CooldownMinutes).InclusiveBetween(1, 1440).WithMessage("Cooldown must be between 1 and 1440 minutes.");
    }
}
