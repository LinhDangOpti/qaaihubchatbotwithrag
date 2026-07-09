using System.Collections.Generic;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Website.Initialization
{

    /// <summary>
    /// Remove redundant # in beginning of hashtag before saving
    /// </summary>
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class HashtagFormatterInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            var events = ServiceLocator.Current.GetInstance<IContentEvents>();
            events.PublishingContent += FormatHashtagBeforeSaving;
            events.CreatingContent += FormatHashtagBeforeSaving;
            events.SavingContent += FormatHashtagBeforeSaving;
        }

        private void FormatHashtagBeforeSaving(object sender, ContentEventArgs e)
        {
            if (e.Content is PublicContentPage publicContentPage)
            {
                IList<string> formattedList = new List<string>();

                if (publicContentPage.HashTags != null && publicContentPage.HashTags.Any())
                {
                    foreach (var hashTag in publicContentPage.HashTags)
                    {
                        var formattedValue = hashTag.StartsWith("#") ? hashTag.Substring(1) : hashTag;

                        formattedList.Add(formattedValue);
                    }

                    publicContentPage.HashTags = formattedList;
                }
            }
        }

        public void Uninitialize(InitializationEngine context)
        {
            var events = ServiceLocator.Current.GetInstance<IContentEvents>();
            events.PublishingContent -= FormatHashtagBeforeSaving;
            events.CreatingContent -= FormatHashtagBeforeSaving;
            events.SavingContent -= FormatHashtagBeforeSaving;
        }
    }
}