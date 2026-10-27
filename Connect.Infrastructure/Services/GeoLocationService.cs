using Connect.Application.Common.Models;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Connect.Infrastructure.Services
{
    public class GeoLocationService(HttpClient _httpClient , IConfiguration _configuration , IPasswordVerifier passwordVerifier) : IGeoLocationService
    {
   
        public async Task<GeoLocationInfo?> GetGeoLocationAsync(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return null;

            try
            {
                string accountId = _configuration["MaxMind:AccountId"] ?? string.Empty;
                string licenseKey = _configuration["MaxMind:LicenseKey"] ?? string.Empty;

                if (string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(licenseKey))
                    return null;

                var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{accountId}:{passwordVerifier.Decrypt(licenseKey)}"));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);

                var url = _configuration["MaxMind:GeoUrl"] + $"{ipAddress}";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                return new GeoLocationInfo
                {
                    IPAddress = ipAddress,
                    City = root.GetProperty("city").GetProperty("names").GetProperty("en").GetString(),
                    Region = root.GetProperty("subdivisions")[0].GetProperty("names").GetProperty("en").GetString(),
                    Country = root.GetProperty("country").GetProperty("names").GetProperty("en").GetString(),
                    PostalCode = root.GetProperty("postal").GetProperty("code").GetString(),
                    Latitude = root.GetProperty("location").GetProperty("latitude").ToString(),
                    Longitude = root.GetProperty("location").GetProperty("longitude").ToString(),
                    TimeZone = root.GetProperty("location").GetProperty("time_zone").GetString(),
                    Network = root.GetProperty("traits").GetProperty("network").GetString(),
                    connectiontype = root.GetProperty("traits").GetProperty("connection_type").GetString(),
                    UserType = root.GetProperty("traits").GetProperty("user_type").GetString(),
                    Isp = root.GetProperty("traits").GetProperty("isp").GetString()
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
               
            }
        }
        public async Task<GeoLocationInfo?> GetGeoLocationIpAddressAsync()
        {

            try
            {
                string accountId = _configuration["MaxMind:AccountId"] ?? string.Empty;
                string licenseKey = _configuration["MaxMind:LicenseKey"] ?? string.Empty;

                if (string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(licenseKey))
                    return null;

                var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{accountId}:{passwordVerifier.Decrypt(licenseKey)}"));
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);

                var url = _configuration["MaxMind:GeoUrl"] + $"me?pretty";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                return new GeoLocationInfo
                {
                    IPAddress = root.GetProperty("traits").GetProperty("ip_address").GetString(),

                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
