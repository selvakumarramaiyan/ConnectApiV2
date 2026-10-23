using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class LoginHistory
    {
        public int Lid { get; set; }
        public int? Userid { get; set; }
        public string? Username { get; set; }
        public DateTime? LoginDate { get; set; }
        public string? IpAddress { get; set; }
        public int? Active { get; set; }          // int in the table, not bool
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Network { get; set; }
        public string? Connectiontype { get; set; }
        public string? UserType { get; set; }
        public string? ISP { get; set; }
        public string? TimeZone { get; set; }
    }
}
