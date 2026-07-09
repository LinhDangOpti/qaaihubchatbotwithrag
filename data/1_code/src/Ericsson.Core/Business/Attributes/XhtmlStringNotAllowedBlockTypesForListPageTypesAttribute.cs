using System;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
namespace Ericsson.Core.Business.Attributes;

/// <summary>
/// This attribute used to verify which block is not allowed
/// inside tinyMce (XhtmlString) prop of specific page or block types
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class XhtmlStringNotAllowedBlockTypesForListPageTypesAttribute : XhtmlStringNotAllowedBlockTypesAttribute
{
    public XhtmlStringNotAllowedBlockTypesForListPageTypesAttribute()
    {
        NotAllowedTypes =
        [
            typeof(HighlightedTeaserBlock),
            typeof(QuoteBlock),
            typeof(CarouselBlock),
            typeof(AutomatedHighlightBlock),
            typeof(ContainerBlock),
            typeof(SocialMediaLinksBlock),
            typeof(TileTeasersBlock),
            typeof(HeadingBlock),
            typeof(OneColumnContainerBlock),
            typeof(BigHeroBlock),
            typeof(SmallHeroBlock),
            typeof(SimpleHeroBlock),
            typeof(HubHeroBlock),
            typeof(HubHeroSmallBlock),
            typeof(CarouselHeroBlock),
            typeof(FreeTextBlock),
            typeof(MenuFeaturedItemBlock),
            typeof(MediaWithOffsetInfoBlock),
            typeof(QuoteWithHighlightedBackgroundBlock),
            typeof(TeaserWithBackgroundImageBlock)
        ];
    }
}