using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public class EmailCommunicationProviderService : ICommunicationProvider
    {
        private readonly EmailSettings _settings;
        private readonly IHostEnvironment _environment;

        public CommunicationChannel Channel =>
            CommunicationChannel.Email;

        public EmailCommunicationProviderService(IHostEnvironment environment,
            IOptions<EmailSettings> options)
        {
            _settings = options.Value;
            _environment = environment;
        }

        public async Task SendAsync(CommunicationMessage message, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(message.Recipient))
                throw new ArgumentException("Recipient is required.");

            if (string.IsNullOrWhiteSpace(message.Subject))
                throw new ArgumentException("Email subject is required.");

            if (message.Body == null)
                throw new ArgumentNullException(nameof(message.Body));

            var subject = message.Subject;

            if (!_environment.IsProduction() &&
                !subject.StartsWith("Dev Testing:", StringComparison.OrdinalIgnoreCase))
            {
                subject = $"Dev Testing: {subject}";
            }

            using var mail = new MailMessage
            {
                From = new MailAddress(
                    _settings.FromEmail,
                    _settings.DisplayName),
                Subject = subject,
                Body = message.Body,
                IsBodyHtml = message.IsBodyHtml
            };

            AddAddresses(mail.To, message.Recipient);
            AddAddresses(mail.CC, message.Cc);
            AddAddresses(mail.Bcc, message.Bcc);

            using var smtp = new SmtpClient(
                _settings.SmtpHost,
                _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(
                    _settings.SmtpUsername,
                    _settings.SmtpPassword)
            };

            cancellationToken.ThrowIfCancellationRequested();

            await smtp.SendMailAsync(mail);
        }

        private static void AddAddresses(
            MailAddressCollection collection,
            string? addresses)
        {
            if (string.IsNullOrWhiteSpace(addresses))
                return;

            foreach (var address in addresses.Split(
                new[] { ',', ';' },
                StringSplitOptions.RemoveEmptyEntries))
            {
                collection.Add(address.Trim());
            }
        }
    }
}
