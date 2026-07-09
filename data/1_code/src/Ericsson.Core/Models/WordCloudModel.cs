using System.Linq;

namespace Ericsson.Core.Models;

public class WordCloudModel
{
    public int Count { get; set; }
            
    public string Word { get; set; }

    public string GetFlattenData()
    {
        return string.Join(",", Enumerable.Repeat(Word.Replace(" ",""), Count));
    }
}