using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using System.Collections.Generic;
using System.Linq;

namespace EPiBootstrapArea.Helpers
{
    /// <summary>This class contains static helper methods to handle content area display options.</summary>
    public static class DisplayOptionsHelper
    {
        public static List<DisplayModeFallback> GetAllDisplayOptions()
        {
            var builtInOptions = new List<DisplayModeFallback>();

            var provider = ServiceLocator.Current.GetInstance<IDisplayModeFallbackProvider>();
            if (provider != null)
            {
                provider.Initialize();
                builtInOptions = provider.GetAll();
            }

            var customModes = ConfigurationContext.Current.CustomDisplayOptions;

            return ConfigurationContext.Current.DisableBuiltinDisplayOptions
                ? customModes
                : builtInOptions.Union(customModes, new DisplayModeFallbackComparer()).ToList();
        }

        public static void RegisterDisplayOptions(List<DisplayModeFallback> fallbacks)
        {
            fallbacks.ForEach(AddDisplayOption);
        }

        private static void AddDisplayOption(DisplayModeFallback mode)
        {
            var options = ServiceLocator.Current.GetInstance<DisplayOptions>();
            var localizationService = ServiceLocator.Current.GetInstance<LocalizationService>();
            var name = "/displayoptions/" + mode.Tag;
            string translatedName;

            try
            {
                translatedName = !localizationService.TryGetString(name, out translatedName) ? mode.Name : name;
            }
            catch
            {
                translatedName = mode.Name;
            }

            options.Add(new DisplayOption
            {
                Id = mode.Tag,
                Name = translatedName,
                Tag = mode.Tag,
                IconClass = mode.Icon
            });
        }

        public static DisplayModeFallback GetDisplayFallback(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) return null;

            var fallBacks = GetAllDisplayOptions();

            return fallBacks.FirstOrDefault(f => f.Tag == tag);
        }


        // TODO: get rid of this static method and refactor to some sort of formatter / class builder / whatever
        // needed only for unittest to access this out of constructor - as there are lot of ceremony going on with injections (want to skip that).
        public static string GetCssClassesForItem(DisplayModeFallback fallback)
        {
            if (fallback == null) return string.Empty;

            var largeScreenClass = string.IsNullOrEmpty(fallback.LargeScreenCssClassPattern)
                                       ? "lg-" + fallback.LargeScreenWidth
                                       : fallback.LargeScreenCssClassPattern.TryFormat(fallback.LargeScreenWidth);

            //var mediumScreenClass = string.IsNullOrEmpty(fallback.MediumScreenCssClassPattern)
            //                           ? "md-" + fallback.MediumScreenWidth
            //                           : fallback.MediumScreenCssClassPattern.TryFormat(fallback.MediumScreenWidth);

            var smallScreenClass = string.IsNullOrEmpty(fallback.SmallScreenCssClassPattern)
                                       ? "sm-" + fallback.SmallScreenWidth
                                       : fallback.SmallScreenCssClassPattern.TryFormat(fallback.SmallScreenWidth);

            var xsmallScreenClass = string.IsNullOrEmpty(fallback.ExtraSmallScreenCssClassPattern)
                                       ? "xs-" + fallback.ExtraSmallScreenWidth
                                       : fallback.ExtraSmallScreenCssClassPattern.TryFormat(fallback.ExtraSmallScreenWidth);

            return string.Join(" ", new[] { largeScreenClass,
                //mediumScreenClass,
                smallScreenClass, xsmallScreenClass }.Where(s => !string.IsNullOrEmpty(s)));
        }

    }
}
