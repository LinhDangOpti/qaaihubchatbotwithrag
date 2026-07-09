using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.ContentProviders.EditorDescription;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.ContentProviders.Models
{
    /// <summary>
    /// content belongs to news providers
    /// </summary>
    public interface INewsProvider : IContent
    {
    }
}
