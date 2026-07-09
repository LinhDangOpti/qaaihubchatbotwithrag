using EPiServer.Shell.ObjectEditing;
using System;
using System.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.User;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// This attribute use for content that have meta data property. It will check current user's permission to see metadata property
    /// </summary>
    public class ShowMetadataPropertyForRolesAttribute : MetadataPropertyModifierBaseAttribute
    {
        private readonly Injected<IUserService> _userService;
        public override bool ShouldCheck => AllowRoles.Any() && Properties.Any();
        public readonly string[] AllowRoles;
        public readonly string[] Properties;
        public ShowMetadataPropertyForRolesAttribute(string[] properties, string[] roles = null)
        {
            AllowRoles = roles ?? Global.CmsAdmins;
            Properties = properties ?? Array.Empty<string>();
        }

        public override bool FilterProperties(ExtendedMetadata metadata)
        {
            return Properties.Any(m => m.Equals(metadata.PropertyName, StringComparison.OrdinalIgnoreCase));
        }

        public override void ModifyMetadata(ExtendedMetadata metadata)
        {
            metadata.ShowForEdit = UserCanAccessProperty ?? false;
        }

        /// <summary>
        /// Get current user's role and check with AllowRoles define in attribute to verify user's permission
        /// </summary>
        protected bool? UserCanAccessProperty
        {
            get
            {
                if (_userCanAccessProperty != null)
                    return _userCanAccessProperty;

                _userCanAccessProperty = _userService.Service.IsUserInRoles(AllowRoles);
                return _userCanAccessProperty;
            }
        }
        private bool? _userCanAccessProperty;
    }
}
