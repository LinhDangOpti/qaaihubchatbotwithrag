using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Attributes
{
    /// <summary>
    ///  Config display options type for content area
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ContentAreaDisplayOptionsAttribute : Attribute, IDisplayMetadataProvider
    {
        private IWebsiteLogger Logger => ServiceLocator.Current.GetInstance<IWebsiteLogger>();

        /// <summary>
        /// Config list block types that can display options in content area
        /// </summary>
        public Type[] AllowedDisplayOptions { get; set; }

        /// <summary>
        /// Config list block types that can't display options in content area
        /// </summary>
        public Type[] RestrictedDisplayOptions { get; set; } = Type.EmptyTypes;

        public ContentAreaDisplayOptionsAttribute(params Type[] allowDisplayOptions)
        {
            AllowedDisplayOptions = allowDisplayOptions ?? Type.EmptyTypes;
        }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {

            try
            {
                if (context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] is not
                    ExtendedMetadata extendedMetadata)
                {
                    return;
                }

                var displayOptions = new DisplayOptionsMode()
                {
                    AllowedDisplayOptions = AllowedDisplayOptions.Select(_ => _.FullName?.ToLowerInvariant()),
                    RestrictedDisplayOptions = RestrictedDisplayOptions.Select(_ => _.FullName?.ToLowerInvariant())
                };

                // add dojo script 
                extendedMetadata.ClientEditingClass = "ericsson/editors/contentArea/custom-display-options";
                // add display options config for script file
                extendedMetadata.EditorConfiguration.Add("customDisplayOptions", displayOptions);
            }
            catch (Exception e)
            {
                Logger.Error(e, "create content area with display options error");
            }

        }
    }

    public class DisplayOptionsMode
    {
        /// <summary>
        /// Config list block types that can display options in content area
        /// </summary>
        public IEnumerable<string> AllowedDisplayOptions { get; set; }

        /// <summary>
        /// Config list block types that can not display options in content area
        /// </summary>
        public IEnumerable<string> RestrictedDisplayOptions { get; set; }
    }
}