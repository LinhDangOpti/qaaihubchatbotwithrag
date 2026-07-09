using EPiServer.DataAbstraction;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// Remove Antiflicker related feature. See #8815. This piece of code needs to be run only once. Remember to remove it in the next sprint.
    /// </summary>
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class AntiflickerRemovalInitializationModule : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            var pageTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository<PageType>>();
            var propertyDefinitionRepository = ServiceLocator.Current.GetInstance<IPropertyDefinitionRepository>();
            foreach (PageType pageType in pageTypeRepository.List())
            {
                foreach (PropertyDefinition propertyDefinition in pageType.PropertyDefinitions)
                {
                    if (propertyDefinition != null && !propertyDefinition.ExistsOnModel && (propertyDefinition.Name == "UseAntiFlickerScript" || propertyDefinition.Name == "AntiFlickerTimeout"))
                    {
                        propertyDefinitionRepository.Delete(propertyDefinition);
                    }
                }
            }
        }

        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}