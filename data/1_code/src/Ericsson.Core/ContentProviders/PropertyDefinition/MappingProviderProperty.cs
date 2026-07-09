using System;
using Castle.Core.Internal;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.ContentProviders.PropertyDefinition
{
    public class MappingProviderProperty : IMappedProvider, ICustomMetadata
    {
        [Required(ErrorMessage = "This field is mandatory")]
        [Display(Name = @"Minisite folder",
            Description = "Select an unique minisite folder to receive copied pages from the global site.")]
        [AllowedTypes(AllowedTypes = new[] { typeof(PublicContentPage), typeof(PlaceholderPage) })]
        public virtual ContentReference ToFolder { get; set; }

        [Display(Name = "Minisite folder structure")]
        public virtual string ToFolderStructure => CreateContentStructure(ToFolder);

        [Display(Name = "Global folder",
            Description = "Select a global folder from where its subpages should be copied over to the minisite.")]
        [AllowedTypes(AllowedTypes = new[] { typeof(PublicContentPage) , typeof(PlaceholderPage) })]
        public virtual ContentReference FromFolder { get; set; }

        [Display(Name = "Global folder structure")]
        public virtual string FromFolderStructure => CreateContentStructure(FromFolder);

        [AllowedTypes(AllowedTypes = new[] { typeof(PublicContentPage), typeof(PlaceholderPage) })]
        [Display(Name = "Separately picked pages",
            Description = @$"Select separate global pages to copy over to the minisite.")]
        public virtual IList<ContentReference> ChildrenReferences { get; set; }

        public string CreateContentStructure(ContentReference reference)
        {
            var contentStructureList = CreateContentStructureList(reference);
            return string.Join("/", contentStructureList);
        }
        public List<string> CreateContentStructureList(ContentReference reference)
        {

            try
            {
                var result = new List<string>();
                var repository = ServiceLocator.Current.GetInstance<IContentRepository>();
                if (ContentReference.IsNullOrEmpty(reference) || !repository.TryGet<PageData>(reference, out var page))
                {
                    return result;
                }
                var ancestors = repository.GetAncestors(reference)
                    .Where(m => m.ContentLink != ContentReference.RootPage)
                    .Select(m => m.Name).Reverse();
                result.AddRange(ancestors);
                result.Add(page.Name);
                return result;
            }
            catch (Exception e)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>().Error(e, "CreateContentStructureList error");
                return new List<string>(0);
            }
        }
        public void BuildCustomMetadata(ExtendedMetadata metadata)
        {
            var data = new Dictionary<string, string>();
            foreach (var propertyInfo in this.GetType().GetProperties())
            {
                var displayAttrs = propertyInfo.GetAttribute<DisplayAttribute>();
                if (displayAttrs == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(displayAttrs.Description))
                {
                    data.Add(propertyInfo.Name, displayAttrs.Description);
                }
            }

            var descriptionJson = JsonConvert.SerializeObject(data, new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
            metadata.AdditionalValues.Add("customDescription", descriptionJson);
        }
    }
}
