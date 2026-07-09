using System;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.User;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier
{
    /// <summary>
    /// Restricted access to property, only allow roles can modify property metadata state  
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RestrictedModifyMetadataAttribute : PropertyModifierBaseAttribute
    {
        private readonly Injected<IUserService> _userService;
        public readonly string[] AllowRoles;
        public RestrictedModifyMetadataAttribute(string[] allowRoles, Type[] displayHandlers) : base(displayHandlers)
        {
            AllowRoles = allowRoles;
        }
        protected override bool ShouldModifyMetadata()
        {
            return !_userService.Service.IsUserInRoles(AllowRoles);
        }
    }
}
