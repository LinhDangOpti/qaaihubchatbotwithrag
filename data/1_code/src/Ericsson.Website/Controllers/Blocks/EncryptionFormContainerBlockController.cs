using EPiServer.Forms.Controllers;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Framework.Web;
using Ericsson.Core.Models.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Controllers.Blocks;

[TemplateDescriptor(AvailableWithoutTag = true,
    Default = true,
    ModelType = typeof(EncryptionFormContainerBlock),
    TemplateTypeCategory = TemplateTypeCategories.MvcPartialController)]
public class EncryptionFormContainerBlockController : FormContainerBlockController
{
    protected override IViewComponentResult InvokeComponent(FormContainerBlock currentBlock)
    {
        return base.InvokeComponent(currentBlock);
    }
}