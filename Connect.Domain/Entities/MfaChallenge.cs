using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class MfaChallenge
    {
        public Guid MfaChallengeId { get; set; }
        public int UserId { get; set; }

        public string Channel { get; set; } = default!;      // "EMAIL" | "SMS"
        public string OtpHash { get; set; } = default!;      // 64 hex chars
        public string? Destination { get; set; }

        public DateTime ExpiresOn { get; set; }
        public DateTime? VerifiedOn { get; set; }

        public int FailedAttempts { get; set; }
        public int ResendCount { get; set; }
        public DateTime? LastSentOn { get; set; }

        public bool IsUsed { get; set; }
        public bool Active { get; set; } = true;

        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public string Purpose { get; set; } = "LOGIN";
    }
}
