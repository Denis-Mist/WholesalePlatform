using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using WholesalePlatform.Application.Common.Interfaces;

namespace WholesalePlatform.Infrastructure.Email;

public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    public SmtpEmailSender(IConfiguration config) => _config = config;

    public async Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        var host = _config["Email:Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            return;
        }

        var port = int.TryParse(_config["Email:Smtp:Port"], out var p) ? p : 587;
        var username = _config["Email:Smtp:Username"];
        var password = _config["Email:Smtp:Password"];
        var from = _config["Email:Smtp:From"] ?? username;
        var enableSsl = bool.TryParse(_config["Email:Smtp:EnableSsl"], out var ssl) ? ssl : true;

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = string.IsNullOrWhiteSpace(username) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(username, password),
        };

        using var message = new MailMessage(from!, toEmail, subject, body);
        await client.SendMailAsync(message, ct);
    }
}

