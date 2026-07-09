using EPiServer.Shell.ObjectEditing;
using System.Linq;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.User;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    /// This attribute use for content that have style tab. It will check current user's permission to see style tab
    /// </summary>
    public class ShowStylePropertyForRolesAttribute : MetadataPropertyModifierBaseAttribute
    {
        private readonly Injected<IUserService> _userService;
        public override bool ShouldCheck => AllowRoles?.Any() == true;
        public readonly string[] AllowRoles;
        public ShowStylePropertyForRolesAttribute(params string[] roles)
        {
            AllowRoles = roles;
        }

        public override bool FilterProperties(ExtendedMetadata metadata)
        {
            return metadata.GroupName == Global.TabGroupNames.StyleSetting && metadata.ShowForEdit;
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
