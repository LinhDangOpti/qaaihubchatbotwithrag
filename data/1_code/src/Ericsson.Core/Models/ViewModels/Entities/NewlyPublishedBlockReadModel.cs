using System;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    public class NewlyPublishedBlockReadModel
    {
        public long Id { get; set; }
        public int ContentId { get; set; }
        public string CultureInfoName { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}