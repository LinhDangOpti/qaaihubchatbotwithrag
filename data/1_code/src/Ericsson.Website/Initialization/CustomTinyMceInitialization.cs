using System.Collections.Generic;
using EPiServer.Cms.TinyMce.Core;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Website.Initialization
{
    /// <summary>
    /// Initialize Tiny MCE version 2
    /// </summary>
    /// <seealso cref="EPiServer.ServiceLocation.IConfigurableModule" />
    [InitializableModule]
    public class CustomTinyMceInitialization : IConfigurableModule
    {
        public void Initialize(InitializationEngine context)
        {
        }

        public void Uninitialize(InitializationEngine context)
        {
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.Configure<TinyMceConfiguration>(config =>
            {
                config.For<HubHeroSmallBlock>(p => p.HeroHeading, config.AddHubHeroHeadingSettings());
                config.For<HubHeroBlock>(p => p.HeroHeading, config.AddHubHeroHeadingSettings());
                config.For<NewsItemBasePage>(a => a.PreambleHtml, config.AddSimpleSettings());
                config.For<NewsItemPage>(a => a.PreambleHtml, config.AddSimpleSettings());
                config.For<PressReleasePage>(a => a.PreambleHtml, config.AddSimpleSettings());
                config.For<HighlightedTextBlock>(c => c.MainBody, config.AddSimpleSettings());
                config.For<BlogPostPage>(c => c.PreambleHtml, config.AddSimpleSettings().Clone().AddSetting("forced_root_block", ""));
                config.For<SiteSettingsPage>(a => a.FooterBottomText, config.AddBottomTextSettings());
                config.For<BarChartBlock>(a => a.InputChartParameters, config.AddChartBlockSettings());
                config.For<DonutChartBlock>(a => a.InputChartParameters, config.AddChartBlockSettings());
                config.For<LineChartBlock>(a => a.InputChartParameters, config.AddChartBlockSettings());
                config.For<AreaChartBlock>(a => a.InputChartParameters, config.AddChartBlockSettings());
                config.For<BubbleChartBlock>(a => a.InputChartParameters, config.AddChartBlockSettings());
                config.For<FreeTextBlock>(a => a.MainBody, config.AddFreeTextBlockSettings());
                config.For<EtrReportPage>(a => a.MainBody, config.AddEtrReportPageSettings());
                config.For<QuoteBlock>(a => a.TextContent, config.AddQuoteBlockSettings());
                config.For<FadingTextBlock>(a => a.TextContent, config.AddFadingTextBlockSettings());
                config.For<SpeakerPage>(a => a.SpeakerName, config.AddHeadingWithFontWeightSelector());
                config.For<SessionPage>(a => a.EventHeading, config.AddHeadingWithFontWeightSelector());
                config.For<VideoTeaserWithTextBlock>(a => a.Heading, config.AddVideoTeaserWithTextBlockSettings());
                config.For<EventTopicPage>(p => p.TopicHeading, config.AddHeadingWithFontWeightSelector());
                config.For<ExpandingTextBlock>(a => a.Text, config.AddFreeTextBlockSettings());
            });
        }
    }
}