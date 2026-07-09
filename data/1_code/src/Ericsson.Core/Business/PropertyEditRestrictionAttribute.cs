using EPiServer.Core;
using EPiServer.Security;
using EPiServer.Shell.ObjectEditing;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// Used for property. Only allowed roles can update value of property
    /// </summary>
    public class PropertyEditRestrictionAttribute : ValidationAttribute, IDisplayMetadataProvider
    {
        public PropertyEditRestrictionAttribute(string[] allowedRoles)
        {
            AllowedRoles = allowedRoles;
        }

        public string[] AllowedRoles { get; set; }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is IContentData content)
            {
                if (!content.Property[validationContext.MemberName].IsModified)
                {
                    return ValidationResult.Success;
                }

                return IsInRole ? ValidationResult.Success : new ValidationResult("You do not have access");
            }

            //This attribute only handles instances of IContentData. return ValidationResult.Success;
            return ValidationResult.Success;
        }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            if (IsInRole)
            {
                return;
            }

            var extendedMetadata = context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] as ExtendedMetadata;
            if (extendedMetadata == null)
            {
                return;
            }
            extendedMetadata.IsReadOnly = true;
        }

        private bool IsInRole => AllowedRoles.Any(r => PrincipalInfo.CurrentPrincipal.IsInRole(r));

    }
}
