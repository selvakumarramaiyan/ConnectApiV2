using Connect.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IGeoLocationService
    {
        Task<GeoLocationInfo?> GetGeoLocationAsync(string ipAddress);
        Task<GeoLocationInfo?> GetGeoLocationIpAddressAsync();
    }
}
