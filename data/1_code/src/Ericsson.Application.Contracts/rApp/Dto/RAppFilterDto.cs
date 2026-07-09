namespace Ericsson.Application.Contracts.rApp.Dto;

public class RAppFilterDto
{
    public int Id { get; set; }
    
    public string Name { get; set; }

    public int Order { get; set; }
    
    public string DisplayName { get; set; }
    
    public List<KeyValuePair<string, int>> Values { get; set; }
}