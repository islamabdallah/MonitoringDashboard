namespace Application.Common.Interfaces;

public interface IEmailService
{
    Task SendReportReadyEmailAsync(string toEmail, string userName, string reportTitle, Guid reportId, CancellationToken cancellationToken = default);
    Task SendAlertEmailAsync(string toEmail, string alertTitle, string alertMessage, CancellationToken cancellationToken = default);
}
