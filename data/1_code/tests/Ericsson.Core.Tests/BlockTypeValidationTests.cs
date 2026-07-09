using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Models.Pages;
using FluentAssertions;
using FluentAssertions.Execution;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Ericsson.Core.Tests
{
    public class BlockTypeValidationTests
    {
        /// <summary>
        /// Verify all block types should have Styles tab (ticket #9595)
        /// </summary>
        [Test]
        public void UT_01_All_Block_Type_Should_Have_Styles_Tabs()
        {
            using (new AssertionScope())
            {
                typeof(ImageBlock).Should().BeDerivedFrom<StyleBlockData>();
                typeof(QuoteBlock).Should().BeDerivedFrom<StyleBlockData>();
                typeof(FreeTextBlock).Should().BeDerivedFrom<StyleBlockData>();
                typeof(DividerBlock).Should().BeDerivedFrom<StyleBlockData>();
                typeof(TeaserEditorialWithVideoBlock).Should().BeDerivedFrom<StyleBlockData>();

                // media block and textWithMediaBlock does not inherit StyleBlockData
                // so verify it has StyleAnimation prop (Fade effect select in Styles tab)
                typeof(KalturaVideoBlock).Should().HaveProperty<string>("StyleAnimation");
                typeof(TextWithKalturaVideoBlock).Should().HaveProperty<string>("StyleAnimation");
            }
        }

        /// <summary>
        /// Verify Site Settings menu should be ordered in alphabetically
        /// </summary>
        [Test]
        public void UT_03_Verify_Site_Settings_Menu_Should_Be_Ordered_In_Alphabetically()
        {
            var analyticsProp = typeof(Global.TabGroupNames).GetField("Analytics");
            var configurationProp = typeof(Global.TabGroupNames).GetField("Configuration");
            var crossSiteContentCopyProp = typeof(Global.TabGroupNames).GetField("GlobalCopyContentSetting");
            var extranetProp = typeof(Global.TabGroupNames).GetField("Extranet");
            var footerProp = typeof(Global.TabGroupNames).GetField("Footer");
            var marketplaceProp = typeof(Global.TabGroupNames).GetField("Marketplace");
            var rootFoldersProp = typeof(Global.TabGroupNames).GetField("RootFolders");
            var settingsProp = typeof(Global.TabGroupNames).GetField("Settings");

            var analyticsDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(analyticsProp!, typeof(DisplayAttribute));
            var configurationDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(configurationProp!, typeof(DisplayAttribute));
            var crossSiteContentCopyDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(crossSiteContentCopyProp!, typeof(DisplayAttribute));
            var extranetDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(extranetProp!, typeof(DisplayAttribute));
            var footerDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(footerProp!, typeof(DisplayAttribute));
            var marketplaceDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(marketplaceProp!, typeof(DisplayAttribute));
            var rootFoldersDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(rootFoldersProp!, typeof(DisplayAttribute));
            var settingsDisplayAttribute = (DisplayAttribute?)Attribute.GetCustomAttribute(settingsProp!, typeof(DisplayAttribute));

            var orders = new int[] {
                analyticsDisplayAttribute.Order,
                configurationDisplayAttribute.Order,
                crossSiteContentCopyDisplayAttribute.Order,
                extranetDisplayAttribute.Order,
                footerDisplayAttribute.Order,
                marketplaceDisplayAttribute.Order,
                rootFoldersDisplayAttribute.Order,
                settingsDisplayAttribute.Order
            };

            orders.Should().BeInAscendingOrder();
        }

        /// <summary>
        /// Verify Timezone location of Event Page should be sorted 
        /// </summary>
        [Ignore("This test is flaky and needs investigation")]
        [Test]
        public void UT_04_Verify_Timezone_Location_Should_Be_Sorted()
        {

            var timezoneProp = typeof(EventPage).GetProperty(nameof(EventPage.TimeZone));
            var selectOneAttribute = timezoneProp?.GetCustomAttribute<SelectOneAttribute>();

            var selectionFactoryType = selectOneAttribute?.SelectionFactoryType;
            var timezones = selectionFactoryType?.GetProperty("Timezones")?.GetValue(null) as List<KeyValuePair<string, string>>;

            // get a collection of timezone with same UTC offset
            var timezoneCollection = timezones?.Where(t => t.Key.Contains("UTC+04:00")).Select(t => t.Key);

            // verify all timezone in same UTC offset should be sorted in alphabetically
            timezoneCollection.Should().BeInAscendingOrder();
        }
    }
}
