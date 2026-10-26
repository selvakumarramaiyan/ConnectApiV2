using Amazon;
using Amazon.Runtime;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Connect.Application.Common.Models;
using Connect.Application.Common.Settings;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public class SmsCommunicationProviderService : ICommunicationProvider
    {
        private readonly AwsSmsSettings _settings;

        private readonly IPasswordVerifier _passwordVerifier;

        public CommunicationChannel Channel =>
            CommunicationChannel.Sms;
        public SmsCommunicationProviderService(IPasswordVerifier passwordVerifier,
                  IOptions<AwsSmsSettings> options)
        {
            _settings = options.Value;
            _passwordVerifier = passwordVerifier;
        }

        public async Task SendAsync(CommunicationMessage message,CancellationToken cancellationToken = default)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (string.IsNullOrWhiteSpace(message.PhoneNumber))
            {
                throw new ArgumentException(
                    "Phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(message.Body))
            {
                throw new ArgumentException(
                    "SMS message is required.");
            }

            if (string.IsNullOrWhiteSpace(_settings.Region))
            {
                throw new InvalidOperationException(
                    "AWS SMS region is not configured.");
            }

            try
            {
                using var smsClient = CreateSmsClient();

                var request = new PublishRequest
                {
                    Message = message.Body,
                    PhoneNumber = message.CountryCode + message.PhoneNumber
                };

                if (!string.IsNullOrWhiteSpace(message.Subject))
                {
                    request.Subject = message.Subject;
                }
                request.MessageAttributes =
                    new Dictionary<string, MessageAttributeValue>
                    {
                            {
                                "AWS.SNS.SMS.SMSType",
                                new MessageAttributeValue
                                {
                                    StringValue = "Transactional",
                                    DataType = "String"
                                }
                            }
                    };
                var response = await smsClient.PublishAsync(
                    request,
                    cancellationToken);


            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                throw new InvalidOperationException(
                    "Failed to send SMS through AWS SNS.",
                    ex);
            }
        }

        private AmazonSimpleNotificationServiceClient CreateSmsClient()
        {
            if (string.IsNullOrWhiteSpace(_settings.AccessKeyId) ||
                string.IsNullOrWhiteSpace(_settings.SecretAccessKey))
            {
                // Prefer an IAM role or the AWS SDK credential
                // provider chain when explicit credentials are absent.
                return new AmazonSimpleNotificationServiceClient(
                    RegionEndpoint.GetBySystemName(_settings.Region));
            }

            var credentials = new BasicAWSCredentials(
                _settings.AccessKeyId.ToString(),
                _passwordVerifier.Decrypt(_settings.SecretAccessKey));

            return new AmazonSimpleNotificationServiceClient(
                credentials,
                RegionEndpoint.APSoutheast1);
        }
    }
}
