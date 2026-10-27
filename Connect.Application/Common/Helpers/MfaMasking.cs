using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Helpers
{
    public static class MfaMasking
    {
        public static string MaskEmail(string email)
        {
            var at = email.IndexOf('@');
            if (at <= 1) return "***" + (at >= 0 ? email[at..] : "");
            return email[0] + new string('*', Math.Max(at - 1, 3)) + email[at..];
        }

        public static string MaskPhone(string phone)
            => phone.Length <= 4 ? "****" : new string('*', phone.Length - 4) + phone[^4..];
    }
}
