using MediatR;

namespace Application.Features.Reports.Commands;

public record GenerateReportCommand(Guid ServerId, string Title, DateTime FromDate, DateTime ToDate, Guid RequestedByUserId) : IRequest<Guid>;
