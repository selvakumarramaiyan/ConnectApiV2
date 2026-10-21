using Connect.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface ICommunicationProvider
    {
        CommunicationChannel Channel { get; }

        Task SendAsync(
            CommunicationMessage message,
            CancellationToken cancellationToken = default);
    }
}
