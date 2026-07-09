using EPiServer.DataAnnotations;
using EPiServer.Forms.Core;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.ServiceLocation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Properties.PropertyLists.PgpCertificates;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks;

[ContentType(GUID = "{8205833E-6408-4147-8FB1-21A5C8C33651}", 
    DisplayName = "Encryption form block",
    GroupName = EPiServer.Forms.Constants.FormElementGroup_Container, Order = 3000)]
[SiteImageUrl(StaticGraphicsFolderPath + "pr-subscription-block.png")]
[ServiceConfiguration(typeof(IFormContainerBlock))]
public class EncryptionFormContainerBlock : FormContainerBlock
{
    [Display(Name = "PGP Certificates", Order = 100, GroupName = Global.TabGroupNames.Content)]
    [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<PgpCertificate>))]
    [CultureSpecific]
    public virtual IList<PgpCertificate> PgpCertificates { get; set; }
}