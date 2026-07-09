using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace EPiBootstrapArea.Providers
{
    public class DefaultDisplayOptionMetadataProvider : IDisplayMetadataProvider
    {
        public DefaultDisplayOptionMetadataProvider() { }

        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            // Extract all AdditionalMetadataAttribute values and add to AdditionalValues
            // Why oh why was this omitted from MVC6????
            if (context.PropertyAttributes != null)
            {
                foreach (object propAttr in context.PropertyAttributes)
                {
                    if (propAttr is DefaultDisplayOptionAttribute addMetaAttr)
                    {
                        context.DisplayMetadata.AdditionalValues.Add($"{nameof(DefaultDisplayOptionMetadataProvider)}__DefaultDisplayOption", addMetaAttr.DisplayOption);
                    }
                }
            }
        }
    }
}
