using System.Collections.Generic;

namespace Ericsson.Core.Models.Interfaces;

public interface IHasWordCloud
{
     IEnumerable<string> WordCloudList { get; set; }
}