using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Html.StringParsing;
using EPiServer.Web;
using System;
using System.Globalization;

namespace EPiBootstrapArea
{
    /// <summary>
    /// Custom content area loader for Ericsson to enable contents fallback to master language on Content Area.
    /// </summary>
    /// <seealso cref="EPiServer.Web.IContentAreaLoader" />
    public class EricssonContentAreaLoader : IContentAreaLoader
    {
        private readonly IContentLanguageSettingsHandler _contentLanguageSettingsHandler;
        private readonly IContentLoader _contentLoader;
        private readonly IContextModeResolver _contextModeResolver;
        private readonly DisplayOptions _displayOptions;
        private readonly IContentLanguageAccessor _languageAccessor;

        public EricssonContentAreaLoader(
          IContentLoader contentLoader,
          IContextModeResolver contextModeResolver,
          DisplayOptions displayOptions,
          IContentLanguageAccessor languageAccessor,
          IContentLanguageSettingsHandler contentLanguageSettingsHandler)
        {
            _contentLoader = contentLoader;
            _contextModeResolver = contextModeResolver;
            _displayOptions = displayOptions;
            _languageAccessor = languageAccessor;
            _contentLanguageSettingsHandler = contentLanguageSettingsHandler;
        }

        public IContent Get(ContentAreaItem contentAreaItem)
        {
            return Get(contentAreaItem, _contextModeResolver.CurrentMode);
        }

        public IContent Get(ContentAreaItem item, ContextMode contextMode)
        {
            var language = _languageAccessor.Language;
            // Use loader options with fallback to master to load content's master language (if not available in current language).
            var loaderOptions1 = new LoaderOptions {LanguageLoaderOption.FallbackWithMaster(language)};
            var loaderOptions2 = loaderOptions1;
            var content = Get(item, loaderOptions2);
            if (contextMode != ContextMode.Preview || !IsMasterFallback(content, language))
                return content;
            return null;
        }

        public DisplayOption LoadDisplayOption(ContentAreaItem contentAreaItem)
        {
            if(contentAreaItem.RenderSettings == null)
                return null;

            contentAreaItem.RenderSettings.TryGetValue(ContentFragment.ContentDisplayOptionAttributeName, out var obj);
            var displayOptionId = obj?.ToString();

            return displayOptionId == null ? null : _displayOptions.Get(displayOptionId);
        }

        private bool IsMasterFallback(IContent content, CultureInfo requestedLanguage)
        {
            if (content is ILocalizable)
                return _contentLanguageSettingsHandler.MatchLanguageSettings(content, requestedLanguage.Name) == LanguageSelectionSource.None;
            return false;
        }

        private IContent Get(ContentAreaItem item, LoaderOptions loaderOptions)
        {
            try
            {
                if (!ContentReference.IsNullOrEmpty(item.ContentLink) && _contentLoader.TryGet(item.ContentLink, loaderOptions, out IContent content1))
                    return content1;
                if (item.ContentGuid != Guid.Empty)
                {
                    if (_contentLoader.TryGet<IContent>(item.ContentGuid, loaderOptions, out var content2))
                        return content2;
                }
            }
            catch (ContentNotFoundException)
            {
            }
            return null;
        }
    }
}
