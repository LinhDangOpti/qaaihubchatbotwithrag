using EPiBootstrapArea;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Mvc;

namespace Ericsson.Core.Business.Rendering
{
    [ServiceConfiguration(typeof(IViewTemplateModelRegistrator))]
    public class TemplateCoordinator : IViewTemplateModelRegistrator
    {
        public const string BlockFolder = "~/Views/Shared/Blocks/";
        public const string PagePartialsFolder = "~/Views/Shared/PagePartials/";
        public const string PagesFolder = "~/Views/Pages/";


        public static void OnTemplateResolved(object sender, TemplateResolverEventArgs args)
        {
            //Disable DefaultPageController for page types that shouldn't have any renderer as pages
            if (args.ItemToRender is IContainerPage && args.SelectedTemplate != null)
            {
                args.SelectedTemplate = null;
            }
        }

        /// <summary>
        /// Registers renderers/templates which are not automatically discovered, 
        /// i.e. partial views whose names does not match a content type's name.
        /// </summary>
        /// <remarks>
        /// Using only partial views instead of controllers for blocks and page partials
        /// has performance benefits as they will only require calls to RenderPartial instead of
        /// RenderAction for controllers.
        /// Registering partial views as templates this way also enables specifying tags and 
        /// that a template supports all types inheriting from the content type/model type.
        /// </remarks>
        public void Register(TemplateModelCollection viewTemplateModelRegistrator)
        {
            viewTemplateModelRegistrator.Add(typeof(IContentData), new TemplateModel
            {
                Name = "NoRendererMessage",
                Inherit = true,
                Tags = new[] { ContentAreaTags.NoRenderer },
                AvailableWithoutTag = false,
                Path = BlockPath("NoRenderer.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.Abstractions.PublicContentPage), new TemplateModel
            {
                Name = "PublicPageStandard",
                Inherit = true,
                AvailableWithoutTag = true,
                Path = PagePartialPath("PublicPageStandard.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.Abstractions.PublicContentPage), new TemplateModel
            {
                Name = "PublicPageSimple",
                Inherit = true,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.SimpleTemplate },
                Path = PagePartialPath("PublicPageSimple.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.Abstractions.PublicContentPage), new TemplateModel
            {
                Name = "PublicPageAdvance",
                Inherit = true,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.FeaturedTemplate },
                Path = PagePartialPath("PublicPageAdvance.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.Abstractions.PublicContentPage), new TemplateModel
            {
                Name = "PublicPageSingle",
                Inherit = true,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.SingleTemplate },
                Path = PagePartialPath("PublicPageSingle.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.BlogPostPage), new TemplateModel
            {
                Name = "BlogTeaserStandard",
                Inherit = false,
                AvailableWithoutTag = true,
                Path = PagePartialPath("BlogTeaserStandard.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.BlogPostPage), new TemplateModel
            {
                Name = "BlogTeaserSimple",
                Inherit = false,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.SimpleTemplate },
                Path = PagePartialPath("BlogTeaserSimple.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.BlogPostPage), new TemplateModel
            {
                Name = "BlogTeaserAdvance",
                Inherit = false,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.FeaturedTemplate },
                Path = PagePartialPath("BlogTeaserAdvance.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.BlogPostPage), new TemplateModel
            {
                Name = "BlogTeaserSingle",
                Inherit = false,
                AvailableWithoutTag = false,
                Tags = new[] { RenderingTags.SingleTemplate },
                Path = PagePartialPath("BlogTeaserSingle.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Blocks.BasePlacementVideoBlock), new TemplateModel
            {
                Name = "TextWithVideoBlock",
                Inherit = true,
                AvailableWithoutTag = true,
                Path = BlockPath("TextWithVideoBlock.cshtml")
            });

            viewTemplateModelRegistrator.Add(typeof(Models.Pages.BadgeTagPage), new TemplateModel
            {
                Name = "BadgeSimple",
                Inherit = false,
                AvailableWithoutTag = true,
                Path = PagePartialPath("BadgeSimple.cshtml")
            });
        }

        private static string BlockPath(string fileName)
        {
            return $"{BlockFolder}{fileName}";
        }

        private static string PagePartialPath(string fileName)
        {
            return $"{PagePartialsFolder}{fileName}";
        }
    }
}
