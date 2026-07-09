namespace Ericsson.Core.Models.Search
{
    public interface IAutocompleteSuggestion
    {
        int Count { get; set; }

        string Label { get; set; }
    }
}
