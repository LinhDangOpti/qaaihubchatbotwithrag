using Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier.PropertiesHandler;
using System;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier
{
    /// <summary>
    /// Only show specific properties for admin group
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ShowModifyMetadataForAdminAttribute : RestrictedModifyMetadataAttribute
    {
        public ShowModifyMetadataForAdminAttribute() : base(new[] { Global.CmsRole.Administrators, Global.CmsRole.CmsAdmins, Global.CmsRole.WebAdmins },
            new[] { typeof(HideProperty) })
        {
        }
    }
}
