using System.Collections.Generic;
using Ericsson.Core.Models.Dds;

namespace Ericsson.Website.Plugins.ScheduleJobsSettings.Backend.Models.ContentMailOwners
{
    public class ContentMailSettingResponse
    {
        public class TypeInfo
        {
            public string Name { get; set; }

            public int Id { get; set; }
        }

        public class LanguageInfo
        {
            public string Name { get; set; }

            public string Id { get; set; }
        }

        public class PageSettings
        {
            public IEnumerable<TypeInfo> ContentTypes { get; set; }

            public IEnumerable<LanguageInfo> Languages { get; set; }
        }

        public PageSettings Config { get; set; } = new PageSettings();

        public ContentOwnerMailDds Settings { get; set; }

    }
}