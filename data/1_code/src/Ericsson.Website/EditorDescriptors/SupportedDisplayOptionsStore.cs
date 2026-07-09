using EPiBootstrapArea;
using EPiServer;
using EPiServer.Shell.Services.Rest;
using EPiServer.Web;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using Ericsson.Core.Models.Blocks.Quote;

namespace Ericsson.Website.EditorDescriptors
{
    [RestStore("supporteddisplayoptions")]
    public class SupportedDisplayOptionsStore : RestControllerBase
    {
        private readonly IContentRepository _contentLoader;
        private readonly DisplayOptions _displayOptions;
        private static Dictionary<string, IEnumerable<string>> TypeTagsMappingsByID;

        static SupportedDisplayOptionsStore()
        {
            TypeTagsMappingsByID = TypeTagsMappings.ToDictionary(m => m.Key.FullName.ToLowerInvariant(), m => m.Value);
        }
        private static readonly Dictionary<string, string> DisplayOptionDictionary = new()
        {
            { "1", ContentAreaTags.FullWidth },
            { "1/2", ContentAreaTags.HalfWidth },
            { "1/3", ContentAreaTags.OneThirdWidth },
            { "1/4", ContentAreaTags.OneQuarterWidth },
            { "2/3", ContentAreaTags.TwoThirdsWidth },
            { "3/4", ContentAreaTags.ThreeQuartersWidth }
        };

        private static IEnumerable<string> _noOptions => Array.Empty<string>();
        private static IEnumerable<string> GetDisplayOptions(params string[] optionsHolder)
        {
            var result = new List<string>();
            foreach (var key in optionsHolder)
            {
                if (DisplayOptionDictionary.TryGetValue(key, out var existedOption))
                {
                    result.Add(existedOption);
                }
            }

            return result;
        }

        public SupportedDisplayOptionsStore(IContentRepository contentLoader, DisplayOptions displayOptions)
        {
            _contentLoader = contentLoader ?? throw new ArgumentNullException("contentLoader");
            _displayOptions = displayOptions ?? throw new ArgumentNullException("displayOptions");
        }

        public RestResultBase Get(string id)
        {
            IEnumerable<string> supportedTags;

            if (!string.IsNullOrWhiteSpace(id) && TypeTagsMappingsByID.TryGetValue(id, out supportedTags))
            {
                var supportedOptions = _displayOptions.Where(x => supportedTags.Contains(x.Tag));
                return Rest(supportedOptions.Select(x => x.Id));
            }

            // Default to all display options.
            return Default();
        }

        private RestResultBase Default()
        {
            return Rest(_displayOptions.Select(x => x.Id));
        }

        private static readonly IEnumerable<string> WidthFull = new List<string>() { ContentAreaTags.FullWidth };
        private static readonly IEnumerable<string> WidthFullTwoThird = new List<string>() { ContentAreaTags.FullWidth, ContentAreaTags.TwoThirdsWidth };
        private static readonly IEnumerable<string> WidthFullTwoThirdHalf = new List<string>() { ContentAreaTags.FullWidth, ContentAreaTags.TwoThirdsWidth, ContentAreaTags.HalfWidth };
        private static readonly IEnumerable<string> WidthFullTwoThirdHalfOneThirdQuater = new List<string>() { ContentAreaTags.FullWidth, ContentAreaTags.TwoThirdsWidth, ContentAreaTags.HalfWidth, ContentAreaTags.OneThirdWidth, ContentAreaTags.OneQuarterWidth };
        private static readonly IEnumerable<string> WidthTwoThirdHalfOneThirdQuater = new List<string>() { ContentAreaTags.TwoThirdsWidth, ContentAreaTags.HalfWidth, ContentAreaTags.OneThirdWidth, ContentAreaTags.OneQuarterWidth };
        private static readonly IEnumerable<string> WidthFullHalfOneThirdTwoThird = new List<string>() { ContentAreaTags.FullWidth, ContentAreaTags.HalfWidth, ContentAreaTags.OneThirdWidth, ContentAreaTags.TwoThirdsWidth };
        private static readonly IEnumerable<string> WidthFullTwoThirdThreeQuaters = new List<string>() { ContentAreaTags.FullWidth, ContentAreaTags.TwoThirdsWidth, ContentAreaTags.ThreeQuartersWidth };
        private static readonly IEnumerable<string> WidthHalfOneThirdTwoThirdFull = new List<string>() { ContentAreaTags.HalfWidth, ContentAreaTags.TwoThirdsWidth, ContentAreaTags.OneThirdWidth, ContentAreaTags.FullWidth };
        // NOTE: might need change this way for supporting addition content types & tags
        private static readonly Dictionary<Type, IEnumerable<string>> TypeTagsMappings = new()
        {
            { typeof(DividerBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(EmbeddableApplicationBlock), WidthFull },
            { typeof(ExpandableBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(GenericFeedsBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(HeadingBlock), WidthFull },
            { typeof(HighlightedTeaserBlock), WidthFull },
            { typeof(HighlightedTextBlock), WidthTwoThirdHalfOneThirdQuater },
            { typeof(ImageBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(ListEditorialBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(PressReleaseSubscriptionFormBlock), WidthFullTwoThird },
            { typeof(SocialMediaFeedsBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(SocialMediaLinksBlock), WidthFull },
            { typeof(TeaserEditorialWithVideoBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(TextWithKalturaVideoBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(TextWithYoutubeVideoBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(TileTeasersBlock), WidthFull },
            { typeof(KalturaVideoBlock), WidthHalfOneThirdTwoThirdFull },
            { typeof(YoutubeVideoBlock), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(GlobalGoalsBlock), WidthFullHalfOneThirdTwoThird },
            { typeof(VideoPage), WidthFullTwoThirdHalfOneThirdQuater },
            { typeof(AutomatedHighlightBlock), WidthFull },
            { typeof(BarChartBlock), WidthFullTwoThirdHalf },
            { typeof(CarouselBlock), WidthFull },
            { typeof(CounterBlock), WidthFullHalfOneThirdTwoThird },
            { typeof(DonutChartBlock), GetDisplayOptions("1/4", "1/3", "1/2") },
            { typeof(ContainerBlock), WidthFull },
            { typeof(LineChartBlock), WidthFullTwoThirdHalf },
            { typeof(SearchBlock), WidthFullTwoThirdThreeQuaters },
            { typeof(GenericSearchBlock), GetDisplayOptions("1", "1/2", "2/3") },
            { typeof(OneColumnContainerBlock), _noOptions },
            { typeof(QuoteBlock), WidthFull },
            { typeof(AreaChartBlock), WidthFullTwoThirdHalf },
            { typeof(BubbleChartBlock), WidthFullTwoThirdHalf },
            { typeof(PopupBlock), _noOptions },
            { typeof(MicrodataFaqBlock), GetDisplayOptions("1/2", "1/3", "2/3", "3/4") },
            { typeof(BoxBlock), GetDisplayOptions("1", "1/2", "1/3", "1/4", "2/3", "3/4") },
            { typeof(PromoBlock), WidthFull },
            { typeof(SmallCarouselBlock), WidthFull },
            { typeof(CurtainBlock), GetDisplayOptions("1") },
            { typeof(OrderedListBlock), GetDisplayOptions("1") },
            { typeof(FadingTextBlock), GetDisplayOptions("1") },
            { typeof(StoryBlock), WidthFull },
            { typeof(ImageGalleryBlock), GetDisplayOptions("1", "1/2", "2/3") },
            { typeof(MediaWithOffsetInfoBlock), GetDisplayOptions("1") },
            { typeof(VideoTeaserWithTextBlock), GetDisplayOptions("1") },
            { typeof(QuoteWithHighlightedBackgroundBlock), GetDisplayOptions("1") },
            { typeof(TeaserWithBackgroundImageBlock), GetDisplayOptions("1") },
            { typeof(SpeakerPage), GetDisplayOptions("1/2", "1/3", "1/4") },
            { typeof(EventTopicPage), GetDisplayOptions("1/2", "1/3", "1/4") },
            { typeof(CounterCollectionBlock), GetDisplayOptions("1") },
            {typeof(TextWithIconBlock), GetDisplayOptions("1") }
        };
    }
}