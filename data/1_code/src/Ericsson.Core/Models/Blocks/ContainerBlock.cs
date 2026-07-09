using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Business.EditorDescriptors;
using Ericsson.Core.Factories;
using System.ComponentModel.DataAnnotations;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Blocks
{
    [ContentType(GUID = "A6BFE114-78A2-44F7-81AB-6C476A79CF57", Order = 30, GroupName = TypeGroupNames.Content)]
    [SiteImageUrl(StaticGraphicsFolderPath + "container-block.png")]
    [DefaultDisplayOption(ContentAreaTags.FullWidth)]
    public class ContainerBlock : SiteBlockData, IFullWidthBlock
    {
        [Display(Order = 100, GroupName = TabGroupNames.Content)]
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(ContainerBlockLayoutSelectionFactory))]
        public virtual string Layout { get; set; }

        [ContentAreaDisplayOptions(AllowedDisplayOptions = new[] { typeof(BoxBlock) })]
        [DefaultDisplayOption(ContentAreaTags.FullWidth)]
        [AllowedTypes(new[] {
            typeof(BarChartBlock),
            typeof(ExpandableBlock),
            typeof(GenericFeedsBlock),
            typeof(HeadingBlock),
            typeof(HighlightedTextBlock),
            typeof(ImageBlock),
            typeof(ListEditorialBlock),
            typeof(MarketoBlock),
            typeof(KalturaVideoBlock),
            typeof(SocialMediaFeedsBlock),
            typeof(TeaserEditorialWithVideoBlock),
            typeof(TextWithKalturaVideoBlock),
            typeof(CounterBlock),
            typeof(DividerBlock),
            typeof(GlobalGoalsBlock),
            typeof(AreaChartBlock),
            typeof(LineChartBlock),
            typeof(DonutChartBlock),
            typeof(BoxBlock),
            typeof(BubbleChartBlock),
            typeof(FormContainerBlock),
            typeof(SessionPage),
            typeof(SpeakerPage),
            typeof(ExpandingTextBlock)
        })]
        [Display(Order = 200, GroupName = TabGroupNames.Content)]
        [CultureSpecific]
        public virtual ContentArea FirstColumn { get; set; }

        [ContentAreaDisplayOptions(AllowedDisplayOptions = new[] { typeof(BoxBlock) })]
        [DefaultDisplayOption(ContentAreaTags.FullWidth)]
        [AllowedTypes(new[] {
            typeof(BarChartBlock),
            typeof(ExpandableBlock),
            typeof(GenericFeedsBlock),
            typeof(HeadingBlock),
            typeof(HighlightedTextBlock),
            typeof(ImageBlock),
            typeof(ListEditorialBlock),
            typeof(MarketoBlock),
            typeof(KalturaVideoBlock),
            typeof(SocialMediaFeedsBlock),
            typeof(TeaserEditorialWithVideoBlock),
            typeof(TextWithKalturaVideoBlock),
            typeof(CounterBlock),
            typeof(DividerBlock),
            typeof(GlobalGoalsBlock),
            typeof(AreaChartBlock),
            typeof(LineChartBlock),
            typeof(DonutChartBlock),
            typeof(BoxBlock),
            typeof(BubbleChartBlock),
            typeof(FormContainerBlock),
            typeof(SessionPage),
            typeof(SpeakerPage),
            typeof(ExpandingTextBlock)
        })]
        [Display(Order = 300, GroupName = TabGroupNames.Content)]
        [CultureSpecific]
        public virtual ContentArea SecondColumn { get; set; }

        public string FirstColumnWidth
        {
            get
            {
                switch (this.Layout)
                {
                    case ContainerBlockLayoutValue.One_Two:
                        return ContainerBlockColumnWidth.OneThirdWidth;

                    case ContainerBlockLayoutValue.One_One:
                        return ContainerBlockColumnWidth.HalfWidth;

                    case ContainerBlockLayoutValue.Two_One:
                        return ContainerBlockColumnWidth.TwoThirdWidth;

                    default:
                        return string.Empty;
                }
            }
        }

        public string SecondColumnWidth
        {
            get
            {
                switch (this.Layout)
                {
                    case ContainerBlockLayoutValue.One_Two:
                        return ContainerBlockColumnWidth.TwoThirdWidth;

                    case ContainerBlockLayoutValue.One_One:
                        return ContainerBlockColumnWidth.HalfWidth;

                    case ContainerBlockLayoutValue.Two_One:
                        return ContainerBlockColumnWidth.OneThirdWidth;

                    default:
                        return string.Empty;
                }
            }
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            Layout = ContainerBlockLayoutValue.Two_One;
        }
    }
}