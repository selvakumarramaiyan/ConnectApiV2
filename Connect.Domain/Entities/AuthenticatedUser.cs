using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class AuthenticatedUser
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}
