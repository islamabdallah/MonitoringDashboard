using FluentValidation;

namespace Application.Features.Reports.Commands;

public class GenerateReportValidator : AbstractValidator<GenerateReportCommand>
{
    public GenerateReportValidator()
    {
        RuleFor(x => x.ServerId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.FromDate).LessThan(x => x.ToDate).WithMessage("From date must be before To date.");
        RuleFor(x => x.ToDate).LessThanOrEqualTo(DateTime.UtcNow.AddDays(1)).WithMessage("To date cannot be in the future.");
        RuleFor(x => x.RequestedByUserId).NotEmpty();
    }
}
