using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models;
using System.Collections.Generic;
using EPiServer.DataAbstraction;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels
{
    public class MetaSettingsViewModel
    {
        public Dictionary<SelectModel, IEnumerable<SelectModel>> Properties { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class SelectModel
    {
        public string Name { get; set; }

        public string Id { get; set; }

        public bool IsSelected { get; set; }
    }

    public class MetadataConfigViewModel
    {
        public MetadataSettingModel Settings { get; set; }

        public string ReturnUrl { get; set; }

        public bool IsPluginMode { get; set; }
    }

    public class LauguageSelectedModel
    {
        public bool IsEnable { get; set; }

        public string LanguageDisplayName { get; set; }

        public string LanguageCode { get; set; }
    }
}