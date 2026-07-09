using EPiServer.Core;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Business.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Business.Initialization
{
    /// <summary>
    /// Register grouping property
    /// </summary>
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Cms.Shell.InitializableModule))]
    public class PropertyDefaultValueInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            context.InitComplete += (sender, args) =>
            {
                var editorRegistry = context.Locate.Advanced.GetService<MetadataHandlerRegistry>();

                //override QBankMediaPicker js file to display QbankID on editor GUI
                editorRegistry.RegisterMetadataHandler(typeof(ContentReference), new CustomQBankMediaPickerEditorDescriptor(), "qbankmedia", EditorDescriptorBehavior.Default);
                
                editorRegistry?.RegisterMetadataHandler(
                    typeof(ContentData),
                    new GroupingPropertyMetadataExtender(ServiceLocator.Current.GetInstance<LocalizationService>()),
                    null,
                    EditorDescriptorBehavior.PlaceLast);

                editorRegistry?.RegisterMetadataHandler(typeof(ContentData), new ModifierPropertiesMetadataExtender(), null, EditorDescriptorBehavior.PlaceLast);

                editorRegistry?.RegisterMetadataHandler(typeof(ContentData), new HideEpiserverPropertiesMetadataExtender(), null, EditorDescriptorBehavior.PlaceLast);
            };
        }

        public void Uninitialize(InitializationEngine context)
        {
        }
    }
}