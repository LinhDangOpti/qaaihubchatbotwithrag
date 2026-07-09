using System;
using System.Collections.Generic;

namespace Ericsson.Core.WebApi.Models.Cookies;

public class CookieInfo
{
    public int CookieId { get; set; }
    public string CookieName { get; set; }
    public string Expire { get; set; }
    public string Type { get; set; }
    public int TypeId { get; set; }
    public int CookieType { get; set; }
    public bool IsDeleted { get; set; }
    public string Domain { get; set; }
    public int DomainId { get; set; }
    public string VendorId { get; set; }
    public string VendorName { get; set; }
    public string VendorUrl { get; set; }
    public string Descr { get; set; }

    public bool IsUnknownVendor()
    {
        return string.IsNullOrEmpty(VendorName) || VendorName.Contains("unknown", StringComparison.OrdinalIgnoreCase);
    }

    public string GetPrivacyUrl()
    {
        var url = "#";
        
        if (string.IsNullOrEmpty(Domain))
            return url;
        
        if (Uri.TryCreate(Domain, UriKind.Absolute, out Uri result))
        {
            return result.ToString();
        }

        if (!Domain.StartsWith("http://") && !Domain.StartsWith("https://"))
        {
            url = "https://" + Domain;
        }
            
        return new Uri(url).ToString();
    }
}

public class Purpose
{
    public string Name { get; set; }

    public string Description { get; set; }

    public List<CookieInfo> Cookies { get; set; }

    public int Order { get; set; }
}