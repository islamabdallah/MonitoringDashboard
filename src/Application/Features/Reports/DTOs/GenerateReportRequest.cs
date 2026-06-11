namespace Application.Features.Reports.DTOs;

public record GenerateReportRequest(Guid ServerId, string Title, DateTime FromDate, DateTime ToDate);
