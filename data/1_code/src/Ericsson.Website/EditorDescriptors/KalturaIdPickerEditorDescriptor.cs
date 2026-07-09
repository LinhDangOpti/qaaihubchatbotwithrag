using EPiServer.ServiceLocation;
using EPiServer.Shell.Modules;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Shell.ObjectEditing.EditorDescriptors;
using Ericsson.Core.Factories;
using System;
using System.Collections.Generic;

namespace Ericsson.Website.EditorDescriptors
{
    [EditorDescriptorRegistration(TargetType = typeof(string), UIHint = "KalturaIdPicker")]
    public class KalturaIdPickerEditorDescriptor : EditorDescriptor
    {
        private Injected<ModuleTable> ModuleTable { get; set; }
        //private readonly Injected<UploadedKalturaFileService> _uploadedKalturaFileService;

        public override void ModifyMetadata(ExtendedMetadata metadata, IEnumerable<Attribute> attributes)
        {
            SelectionFactoryType = typeof(KalturaIdSelectionFactory);
            ClientEditingClass = "ericsson/editors/EditableSelectEditor";
            //ClientEditingClass = "ericsson/editors/KalturaIdPicker";

            // these credited from the EPiServer.Shell.ObjectEditing.AutoSuggestSelectionAttribute
            string sellPath = ModuleTable.Service.ResolvePath("Shell", "stores/selectionquery");
            metadata.EditorConfiguration.Add("storeurl", $"{sellPath}/{SelectionFactoryType.FullName}/");
            metadata.CustomEditorSettings.Add("uiType", metadata.ClientEditingClass);
            metadata.CustomEditorSettings.Add("uiWrapperType", "flyout"); 
            metadata.EditorConfiguration.Add("class", "epiMediumTextBox");

            //var kalturaInfos = _uploadedKalturaFileService.Service.GetAllItems(EPiServerProfile.Current.UserName, metadata.InitialValue?.ToString());
            ////These settings will be passed to the constructor of the editor widget.
            //metadata.EditorConfiguration.Add("kalturaData", kalturaInfos);

            base.ModifyMetadata(metadata, attributes);
        }
    }
}