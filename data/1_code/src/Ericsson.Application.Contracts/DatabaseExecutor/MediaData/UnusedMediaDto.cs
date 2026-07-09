namespace Ericsson.Application.Contracts.DatabaseExecutor.MediaData;

public class UnusedMediaDto
{
    public List<UnusedMediaItemDto> Items { get; set; }

    public int TotalRecords { get; set; }
}

public class UnusedMediaItemDto
{
    public int ContentId { get; set; }

    public string Name { get; set; }
}