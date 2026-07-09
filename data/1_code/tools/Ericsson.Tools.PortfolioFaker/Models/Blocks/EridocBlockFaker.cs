using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;

namespace Ericsson.Tools.PortfolioFaker.Models.Blocks;

[ContentType(DisplayName = "Eridoc block faker", GUID = "0F4191D1-98EE-439F-8EAA-9686B8B6ECD3",
    Description = "",
    AvailableInEditMode = false)]
public class EridocBlockFaker : BlockData
{
    public virtual string Title { get; set; }
    public virtual string Description { get; set; }
    public virtual string DocumentNumber { get; set; }
    public virtual string DocumentType { get; set; }
    
    [Display(Description = "PDF only. eg: pdf")]
    public virtual string Format { get; set; }
    
    [Display(Description = "Number and alphabet only. eg: 12345AB")]
    public virtual string ObjectId { get; set; }
    public virtual string Revision { get; set; }
    public virtual int Size { get; set; }
}