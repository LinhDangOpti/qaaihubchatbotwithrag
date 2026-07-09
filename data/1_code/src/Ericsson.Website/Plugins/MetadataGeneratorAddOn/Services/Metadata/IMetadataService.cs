using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models.DynamicStore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Services.Metadata
{
    public interface IMetadataService
    {
        void UpdateModifiedDate(DateTime dateTime);
        
        Task AppendRelatedPages(SiteBlockData siteBlockData);
        
        Task AppendPendingPublishPages(IEnumerable<PublicContentPage> pages, DateTime modifyDate);
        
        bool DeleteQueuePage(MetadataModel page, ref DateTime modifyDate);
        IEnumerable<PublicContentPage> GetPagesInQueue();
        
        IEnumerable<MetadataModel> GetQueueRelatedPages();
        
        DateTime GetModifiedDate();
    }
}
