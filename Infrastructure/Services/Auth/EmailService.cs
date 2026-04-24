using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
{
    var fromEmail = _configuration["Email:From"];
    var password = _configuration["Email:Password"];
    var host = _configuration["Email:SmtpServer"];
    var port = int.Parse(_configuration["Email:Port"] ?? "587");

    if (string.IsNullOrWhiteSpace(fromEmail))
        throw new Exception("Sender email is missing. Check appsettings.json -> Email:From");

    if (string.IsNullOrWhiteSpace(password))
        throw new Exception("Sender password is missing. Check appsettings.json -> Email:Password");

    if (string.IsNullOrWhiteSpace(host))
        throw new Exception("SMTP host is missing. Check appsettings.json -> Email:SmtpServer");

    if (string.IsNullOrWhiteSpace(toEmail))
        throw new Exception("Recipient email is empty.");

    var email = new MimeMessage();
    email.From.Add(MailboxAddress.Parse(fromEmail));
    email.To.Add(MailboxAddress.Parse(toEmail));
    email.Subject = subject;
    email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
    {
        Text = body
    };

    using var smtp = new MailKit.Net.Smtp.SmtpClient();
    await smtp.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.StartTls);
    await smtp.AuthenticateAsync(fromEmail, password);
    await smtp.SendAsync(email);
    await smtp.DisconnectAsync(true);
}
}