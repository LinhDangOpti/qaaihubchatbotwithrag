using Castle.Core.Internal;
using EPiServer.Find.Helpers;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.Rendering
{
    [ServiceConfiguration(IncludeServiceAccessor = false)]
    public class ModifierPropertiesMetadataExtender : IMetadataExtender
    {
        private readonly IWebsiteLogger _websiteLogger;

        public ModifierPropertiesMetadataExtender()
        {
            _websiteLogger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
        }

        public void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            try
            {
                var modifiersAttributes = metadata.Model.GetType()
                    .GetAttributes<MetadataPropertyModifierBaseAttribute>(true)
                    .Where(m => m.ShouldCheck).ToList();
                if (!modifiersAttributes.Any())
                {
                    return;
                }

                var list = metadata.Properties.Select(m => m.PropertyName).ToList();
                foreach (var modifier in modifiersAttributes)
                {
                    metadata.Properties
                        .Where(m => modifier.FilterProperties(m))
                        .ForEach(m =>
                        {
                            modifier.ModifyMetadata(m);
                        });
                }
            }
            catch (Exception e)
            {
                _websiteLogger.Error(e, "fail modify metadata");
            }
        }
    }
}