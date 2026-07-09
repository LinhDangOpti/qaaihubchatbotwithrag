using EPiServer.Core;

namespace Ericsson.Core.Models.Interfaces;

// Define the chart block 
public interface IChartBlock
{
    XhtmlString InputChartParameters { get; set; }
    
    // This property is a flag used to detect whether a chart block is being processed by a scheduled job.
    bool IsColorUpdated { get; set; }
}