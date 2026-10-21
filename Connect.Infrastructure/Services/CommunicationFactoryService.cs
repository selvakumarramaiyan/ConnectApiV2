using Connect.Application.Common.Models;
using Connect.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public class CommunicationFactoryService : ICommunicationFactory
    {
        private readonly IEnumerable<ICommunicationProvider> _providers;

        public CommunicationFactoryService(
            IEnumerable<ICommunicationProvider> providers)
        {
            _providers = providers;
        }

        public ICommunicationProvider GetProvider(
            CommunicationChannel channel)
        {
            var provider = _providers.FirstOrDefault(
                p => p.Channel == channel);

            if (provider == null)
            {
                throw new NotSupportedException(
                    $"Communication channel '{channel}' is not registered.");
            }

            return provider;
        }
    }
}
