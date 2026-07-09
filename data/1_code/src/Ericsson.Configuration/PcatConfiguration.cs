using Microsoft.Extensions.Configuration;

namespace Ericsson.Configuration;

public class PcatConfiguration
{
    private const string _sectionName = "pcatApi";

    public PcatConfiguration(IConfiguration configuration)
    {
        configuration.GetSection(_sectionName).Bind(this);
    }

    public string PcatStructureApi { get; set; }
    public string PcatClientId { get; set; }
    public string PcatClientSecret { get; set; }
    public string PcatApiKey { get; set; }
    public string PcatDetailApi { get; set; }
}