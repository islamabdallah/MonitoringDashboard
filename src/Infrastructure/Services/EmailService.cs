using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger) => _logger = logger;

    public Task SendReportReadyEmailAsync(string toEmail, string userName, string reportTitle, Guid reportId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL SIMULATED] To: {ToEmail} | Subject: Report Ready - {ReportTitle} | " +
            "Body: Hi {UserName}, your report '{ReportTitle}' (ID: {ReportId}) is ready for download.",
            toEmail, reportTitle, userName, reportTitle, reportId);

        return Task.CompletedTask;
    }

    public Task SendAlertEmailAsync(string toEmail, string alertTitle, string alertMessage, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL SIMULATED] To: {ToEmail} | Subject: Alert - {AlertTitle} | Body: {AlertMessage}",
            toEmail, alertTitle, alertMessage);

        return Task.CompletedTask;
    }
}
