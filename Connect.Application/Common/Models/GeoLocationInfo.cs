using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Common.Models
{
    public class GeoLocationInfo
    {
        public string? IPAddress { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? TimeZone { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? Network { get; set; }
        public string? connectiontype { get; set; }
        public string? UserType { get; set; }
        public string? Isp { get; set; }
    }
}
