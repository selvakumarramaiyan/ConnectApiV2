using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface ITemplateRenderer
    {
        Task<string> RenderAsync(
         string fileName,                          // e.g. "MfaOtp.html" or "MfaOtp.txt"
         Dictionary<string, string?> values,       // e.g. ["Otp"] = "123456"  ->  replaces {{Otp}}
         CancellationToken ct = default);
    }
}
