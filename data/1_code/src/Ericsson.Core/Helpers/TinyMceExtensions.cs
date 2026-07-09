using EPiServer.Cms.TinyMce.Core;

namespace Ericsson.Core.Helpers
{
    public static class TinyMceExtensions
    {
        private const int DEFAULT_HEIGHT = 300;
        private const int DEFAULT_WIDTH = 585;
        
        public static TinyMceSettings AddQuoteBlockSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone()
                .DisableMenubar()
                .AddDefaultSizes()
                .AddExternalPlugin("quote-block-font-weight-tinymce", "/ClientResources/Scripts/Editors/Tinymce/quote-block/quoteblock-font-weight-plugin.js")
                .AddExternalPlugin("quote-block-font-size-tinymce", "/ClientResources/Scripts/Editors/Tinymce/quote-block/quoteblock-font-size-plugin.js")
                .AddEpiserverSupport()
                .InitializationScript("ericsson/editors/Tinymce/quote-block/quote-block-tinymce-settings");
        }

        public static TinyMceSettings AddFreeTextBlockSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone()
                .DisableMenubar()
                .AddMediumSizes()
                .AddPlugin("wordcount anchor code searchreplace fullscreen lists")
                .AddExternalPlugin("freetext-font-weight-tinymce", "/ClientResources/Scripts/Editors/Tinymce/free-text-block/freetext-font-weight-plugin.js")
                .AddExternalPlugin("freetext-font-size-tinymce", "/ClientResources/Scripts/Editors/Tinymce/free-text-block/freetext-font-size-plugin.js")
                .AddExternalPlugin("freetextblockplugin", "/ClientResources/Scripts/Editors/Tinymce/free-text-block/free-text-block-tinymce-plugin.js")
                .AddEpiserverSupport()
                .InitializationScript("ericsson/editors/Tinymce/free-text-block/free-text-block-tinymce-settings")
                .AddSetting("preview_styles", "line-height font-size font-weight font-family");
        }
        
        public static TinyMceSettings AddEtrReportPageSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone()
                .AddMediumSizes()
                .DisableMenubar()
                .AddPlugin("media wordcount anchor code table searchreplace fullscreen lists")
                .AddExternalPlugin("freetext-font-weight-tinymce", "/ClientResources/Scripts/Editors/Tinymce/free-text-block/freetext-font-weight-plugin.js")
                .AddExternalPlugin("etrreport-font-size-tinymce", "/ClientResources/Scripts/Editors/Tinymce/EtrReport/etr-report-font-size-plugin.js")
                .AddExternalPlugin("etr-report-tinymce-plugin", "/ClientResources/Scripts/Editors/Tinymce/EtrReport/etr-report-tinymce-plugin.js")
                .AddExternalPlugin("freetextblockplugin", "/ClientResources/Scripts/Editors/Tinymce/free-text-block/free-text-block-tinymce-plugin.js")
                .AddEpiserverSupport()
                .InitializationScript("ericsson/editors/Tinymce/EtrReport/etr-report-tinymce-settings");
        }

        public static TinyMceSettings AddChartBlockSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone().ClearPlugins().DisableMenubar().AddMediumSizes()
                .AddPlugin("media wordcount anchor code table searchreplace fullscreen")
                .Toolbar("epi-link anchor | epi-personalized-content | cut copy pastetext | removeformat | fullscreen code | forecolor",
                    "bold superscript subscript | numlist bullist styles undo redo | searchreplace",
                    "table tableprops tabledelete | tablerowprops tablecellprops | tableinsertrowbefore tableinsertrowafter tabledeleterow | tableinsertcolbefore tableinsertcolafter tabledeletecol | tablesplitcells tablemergecells")
                .AddSetting("color_map", GetEdsColorPalette())
                .AddSetting("custom_colors", false)
                .AddSetting("force_hex_color", "rgb_only")
                .StyleFormats(new { title = "Normal", format = "p" },
                    new { title = "Heading 2", format = "h2" },
                    new { title = "Heading 3", format = "h3" },
                    new { title = "Heading 4", format = "h4" },
                    new { title = "Heading 5", format = "h5" },
                    new { title = "EDS Table", classes = "eds-table", selector = "table" });
        }

        public static TinyMceSettings AddBottomTextSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone().ClearPlugins().DisableMenubar().AddDefaultSizes()
                .AddPlugin("epi-link")
                .Toolbar("epi-link")
                .AddPlugin("code")
                .AppendToolbar("code")
                .AddSetting("valid_elements", "*[*]")
                .AddSetting("valid_children", "+body[style]")
                .AddSetting("extended_valid_elements", "script[language|type|src]");
        }
        
        public static TinyMceSettings AddFadingTextBlockSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone().ClearPlugins().DisableMenubar().AddMediumSizes()
                .Toolbar("bold removeformat")
                .DisableMenubar()
                .AddSetting("forced_root_block", "div")
                .AddSetting("valid_elements", "strong,b,i,span");
        }
        
        public static TinyMceSettings AddHubHeroHeadingSettings(this TinyMceConfiguration config)
        {
            return config.AddHeadingWithFontWeightSelector()
                    .AddCommonPlugins(true)
                    .AddSetting("forced_root_block", "h1")
                    .AddSetting("valid_elements", "br,strong[style],b[style],i[style],span[style]");
        }
        
        /// <summary>
        /// Tinymce setting for headings with font weight, span, bold and italic options
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static TinyMceSettings AddHeadingWithFontWeightSelector(this TinyMceConfiguration config)
        {
            return config.Default()
                .Clone()
                .ClearPlugins()
                .DisableMenubar()
                .AddEricssonStyles()
                .AddCustomFontWeightToolbar()
                .AppendToolbar("undo | redo | removeformat")
                .AddSetting("forced_root_block", "div")
                .AddSetting("valid_elements", "strong[style],b[style],i[style],span[style]");
        }
        
        public static TinyMceSettings AddSimpleSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone().ClearPlugins().DisableMenubar().AddDefaultSizes()
                .AddPlugin("lists")
                .Toolbar("numlist bullist removeformat");
        }
        
        public static TinyMceSettings AddDefaultSizes(this TinyMceSettings settings)
        {
            return settings.Height(DEFAULT_HEIGHT).Width(DEFAULT_WIDTH).Resize(TinyMceResize.Both);
        }

        public static TinyMceSettings AddMediumSizes(this TinyMceSettings settings)
        {
            return settings.Height(500).Width(600).Resize(TinyMceResize.Both);
        }
        
        public static string[] GetEdsColorPalette()
        {
            return
            [
                "878787", "Categorical 1",
                "976CF4", "Categorical 2",
                "23969A", "Categorical 3",
                "E65D6A", "Categorical 4",
                "333333", "Categorical 5",
                "B98327", "Categorical 6",
                "8087AD", "Categorical 7",
                "E75FA0", "Categorical 8",
                "3E0DA9", "Categorical 9",
                "9B3213", "Categorical 10",
                "5B85D0", "Categorical 11",
                "4D0C2B", "Categorical 12",
                "D82177", "Categorical 13",
                "0C3B35", "Categorical 14",
                "7695B0", "Categorical 15",
                "74132A", "Categorical 16",
                "3E4461", "Categorical 17",
                "CF4219", "Categorical 18",
                "5B4013", "Categorical 19",
                "BD1F44", "Categorical 20"
            ];
        }
        
        private static TinyMceSettings AddEricssonStyles(this TinyMceSettings tinyMceSettings)
        {
            return tinyMceSettings.AddEdsStylesCss().AddCustomCss();
        }
        
        private static TinyMceSettings AddEdsStylesCss(this TinyMceSettings tinyMceSettings)
        {
            return tinyMceSettings.ContentCss("/static/styles/eds-libraries.css");
        }
        
        private static TinyMceSettings InitializationScriptWithPath(this TinyMceSettings tinyMceSettings, string scriptPath)
        {
            return tinyMceSettings.InitializationScript(GetJsPath(scriptPath));
        }
        
        private static TinyMceSettings AddPluginWithPath(this TinyMceSettings tinyMceSettings, string name, string scriptPath)
        {
            return tinyMceSettings.AddExternalPlugin(name, GetJsPath(scriptPath));
        }
        
        private static TinyMceSettings AddCustomFontWeightToolbar(this TinyMceSettings tinyMceSettings, string toolbars = null)
        {
            var toolbar = string.IsNullOrEmpty(toolbars) ? "fontWeightSelect" : $"fontWeightSelect | {toolbars}";
            return tinyMceSettings
                .AppendToolbar("fontWeightSelect")
                .AddPluginWithPath("custom-font-weight", "/custom-font-weight/custom-font-weight-plugin.js");
        }

        private static TinyMceSettings AddCommonPlugins(this TinyMceSettings tinyMceSettings,
            bool useBrTagAsLineBreak = true)
        {
            tinyMceSettings =  tinyMceSettings
                .AddSetting("useBrTagAsLineBreak", useBrTagAsLineBreak)
                .AddPluginWithPath("common-plugins", "/common-plugins/common-plugin.js");

            return tinyMceSettings;
        }
        
        private static TinyMceSettings AddCustomCss(this TinyMceSettings tinyMceSettings)
        {
            return tinyMceSettings
                .AddSetting("content_style",
                    " body { margin: 0 0.25rem!important; } p { font-size: 22px; line-height: 28px; }");
        }

        private static string GetPluginPath(string filePath)
        {
            return $"/ClientResources/Scripts/Editors/tinyMCE/{filePath.TrimStart('/')}";
        }
        
        private static string GetJsPath(string filePath)
        {
            return $"/ClientResources/Scripts/Editors/tinyMCE/{filePath.TrimStart('/')}";
        }
        
        public static TinyMceSettings AddVideoTeaserWithTextBlockSettings(this TinyMceConfiguration config)
        {
            return config.Default().Clone()
                .DisableMenubar()
                .AddDefaultSizes()
                .AddExternalPlugin("video-teaser-with-text-block-font-weight-tinymce", "/ClientResources/Scripts/Editors/Tinymce/video-teaser-with-text-block/video-teaser-with-textblock-font-weight-plugin.js")
                .AddEpiserverSupport()
                .InitializationScript("ericsson/editors/Tinymce/video-teaser-with-text-block/video-teaser-with-text-block-tinymce-settings");
        }
    }
}
