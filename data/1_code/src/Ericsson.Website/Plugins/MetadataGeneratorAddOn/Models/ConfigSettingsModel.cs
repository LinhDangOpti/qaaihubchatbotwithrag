using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models
{
    public class MetadataSettingModel
    {
        [Required][Range(300, 3600)] public int RefreshInterval { get; set; } = 60 * 10;

        [Required] public string WordCloudApi { get; set; }

        public int PageSize { get; set; } = 10;

        public bool ForcePublish { get; set; } = true;

        [Required] public List<string> Languages { get; set; } = new() { "en" };

        [Required] public long TimeToLiveOfPage { get; set; }

        [Required] public string ClientId { get; set; }

        [Required] public string ClientSecret { get; set; }

        public bool IgnoreUpperCase { get; set; }

        [Required]
        public List<int> TypesForGeneratingJob { get; set; }

        public Guid SiteGuidForGeneratingJob { get; set; }

        public bool GenereateOldType { get; set; }

        [Required] public string RootIdForGeneratingJob { get; set; }

        [BindNever] public IDictionary<string, string> MappingDictionary { get; set; }

        public bool DisablePlugin { get; set; }

        public bool OnlyGenerateNoWordCloudPage { get; set; } = false;

        public double DaysToKeepPublishJobLog { get; set; } = 1;

        public double DaysToKeepBulkJobLog { get; set; } = 30;

        [Range(0, int.MaxValue)]
        public double DelayMinutesRunGenerate { get; set; } = 5;

        public IDictionary<string, string> GetMappingDictionary(string mappingJson)
        {
            if (string.IsNullOrWhiteSpace(mappingJson))
            {
                return new Dictionary<string, string>();
            }

            try
            {
                var dictionary = JsonConvert.DeserializeObject<IDictionary<string, string>>(mappingJson);
                var formatMappingDictionary = FormatMappingDictionary(dictionary);
                return formatMappingDictionary;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return new Dictionary<string, string>();
            }
        }

        [JsonIgnore]
        public string MappingDictionaryJson
        {
            get
            {
                try
                {
                    return JsonConvert.SerializeObject(MappingDictionary);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return "";
                }
            }
            set => MappingDictionary = GetMappingDictionary(value);
        }

        public static MetadataSettingModel CreateDefault()
        {
            return new MetadataSettingModel()
            {
                ForcePublish = true,
                WordCloudApi = "https://search-acc-utility.internal.ericsson.com/np-chunking-utility/getChunks",
                PageSize = 10,
                RefreshInterval = 300,
                Languages = new List<string>() { "en" },
                TimeToLiveOfPage = 10,
                ClientId = "8bab66e7f17802ca9bf4f91b52fb03b4.access",
                ClientSecret = "14a83f80351795f85fbb7088725e03fcc6b7957f55795a90bcf27ac39066b5c9",
                DaysToKeepPublishJobLog = 1,
                DaysToKeepBulkJobLog = 30,
            };
        }

        public Dictionary<string, string> FormatMappingDictionary(IDictionary<string, string> dictionaryList)
        {
            try
            {
                if (dictionaryList?.Any() != true)
                {
                    return new Dictionary<string, string>();
                }

                var formatDictionary = new Dictionary<string, string>();
                foreach (var key in dictionaryList.Keys
                             .Where(m => !string.IsNullOrWhiteSpace(m))
                             .Select(m => m.Trim())
                             .OrderBy(m => m))
                {
                    if (formatDictionary.ContainsKey(key))
                    {
                        formatDictionary[key] = dictionaryList[key];
                    }
                    else
                    {
                        formatDictionary.Add(key, dictionaryList[key]);
                    }
                }

                return formatDictionary;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return new Dictionary<string, string>();
            }
        }

        public MetadataGeneratorDDSSetting CreateDatabaseSettings()
        {
            return new MetadataGeneratorDDSSetting()
            {
                ForcePublish = ForcePublish,
                WordCloudApi = WordCloudApi,
                PageSize = PageSize,
                RefreshInterval = RefreshInterval,
                Languages = Languages,
                TimeToLiveOfPage = TimeToLiveOfPage,
                ClientId = ClientId,
                ClientSecret = ClientSecret,
                MappingDictionary = MappingDictionary,
                IgnoreUpperCase = IgnoreUpperCase,
                RootIdForGeneratingJob = RootIdForGeneratingJob,
                TypesForGeneratingJob = TypesForGeneratingJob,
                GenereateOldType = GenereateOldType,
                SiteGuidForGeneratingJob = SiteGuidForGeneratingJob,
                DisablePlugin = DisablePlugin,
                DaysToKeepBulkJobLog = DaysToKeepBulkJobLog,
                DaysToKeepPublishJobLog = DaysToKeepPublishJobLog,
                OnlyGenerateNoWordCloudPage = OnlyGenerateNoWordCloudPage,
                DelayMinutesRunGenerate = DelayMinutesRunGenerate
            };
        }

    }
}