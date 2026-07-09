using System;
using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration.Authentication;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public JwtOptions(IConfiguration configuration)
    {
        configuration.GetSection(SectionName).Bind(this);
    }
    
    public string Issuer { get; set; }
    
    public string Audience { get; set; }
    
    public string[] Audiences { get; set; }
    
    public string SecretKey { get; set; }
    
    public TimeSpan ExpiredTime { get; set; }
}