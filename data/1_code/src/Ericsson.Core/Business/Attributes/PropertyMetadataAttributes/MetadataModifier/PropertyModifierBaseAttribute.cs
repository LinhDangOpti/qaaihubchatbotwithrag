using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Services.Interfaces.Logging;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System;
using System.Linq;

namespace Ericsson.Core.Business.Attributes.PropertyMetadataAttributes.MetadataModifier
{
    /// <summary>
    /// Attribute to modify display state of property
    /// </summary>
    public abstract class PropertyModifierBaseAttribute : Attribute, IDisplayMetadataProvider
    {
        /// <summary>
        /// List types which handle display state of property (show, hide, readonly) - sample: HideProperty, ReadOnlyProperty
        /// </summary>
        private readonly Type[] _displayHandlers;
        protected readonly IWebsiteLogger WebsiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        
        /// <summary>
        /// determine if this property in current context can be modified or not (normally related to roles...) 
        /// </summary>
        /// <returns></returns>
        protected abstract bool ShouldModifyMetadata();

        protected PropertyModifierBaseAttribute(params Type[] displayHandlers)
        {
            _displayHandlers = displayHandlers;
        }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            try
            {
                if (!ShouldModifyMetadata() || _displayHandlers?.Any() != true)
                {
                    return;
                }
                var extendedMetadata = context.DisplayMetadata.AdditionalValues[ExtendedMetadata.ExtendedMetadataDisplayKey] as ExtendedMetadata;
                
                // with each handler, we run it's modifier to change property metadata state
                foreach (var metadataType in _displayHandlers.Where(type => typeof(IMetadataDisplayHandler).IsAssignableFrom(type)))
                {
                    try
                    {
                        var instance = Activator.CreateInstance(metadataType);
                        if (instance is IMetadataDisplayHandler metadataDisplayHandler)
                        {
                            metadataDisplayHandler.ModifyMetadata(extendedMetadata);
                        }
                    }
                    catch (Exception e)
                    {
                        WebsiteLogger.Error(e, $"{metadataType?.Name} error");
                    }
                }
            }
            catch (Exception e)
            {
                WebsiteLogger.Error(e, "CreateDisplayMetadata error");
            }

        }
    }
}
