using System.Collections.Generic;

namespace EPiBootstrapArea.Providers
{
    public class DisplayModeFallbackDefaultProvider : IDisplayModeFallbackProvider
    {
        public void Initialize()
        {
        }

        public virtual List<DisplayModeFallback> GetAll()
        {
            var initialData = new List<DisplayModeFallback>
            {
                new()
                {
                    Name = DisplayModes.FullWidth,
                    Tag = ContentAreaTags.FullWidth,
                    LargeScreenWidth = 12,
                    MediumScreenWidth = 12,
                    SmallScreenWidth = 12,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--full"
                },
                new()
                {
                    Name = DisplayModes.HalfWidth,
                    Tag = ContentAreaTags.HalfWidth,
                    LargeScreenWidth = 6,
                    MediumScreenWidth = 6,
                    SmallScreenWidth = 6,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--half"
                },
                new()
                {
                    Name = DisplayModes.OneThirdWidth,
                    Tag = ContentAreaTags.OneThirdWidth,
                    LargeScreenWidth = 4,
                    MediumScreenWidth = 6,
                    SmallScreenWidth = 6,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--one-third"
                },
                new()
                {
                    Name = DisplayModes.TwoThirdsWidth,
                    Tag = ContentAreaTags.TwoThirdsWidth,
                    LargeScreenWidth = 8,
                    MediumScreenWidth = 12,
                    SmallScreenWidth = 12,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--two-thirds"
                },
                new()
                {
                    Name = DisplayModes.OneQuarterWidth,
                    Tag = ContentAreaTags.OneQuarterWidth,
                    LargeScreenWidth = 3,
                    MediumScreenWidth = 6,
                    SmallScreenWidth = 6,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--one-quarter"
                },
                new()
                {
                    Name = DisplayModes.ThreeQuartersWidth,
                    Tag = ContentAreaTags.ThreeQuartersWidth,
                    LargeScreenWidth = 9,
                    MediumScreenWidth = 12,
                    SmallScreenWidth = 12,
                    ExtraSmallScreenWidth = 12,
                    Icon = "epi-icon__layout--three-quarters"
                },
            };

            return initialData;
        }
    }
}