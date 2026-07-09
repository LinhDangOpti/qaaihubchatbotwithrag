using EPiServer;
using EPiServer.Core;
using EPiServer.Core.Routing;
using EPiServer.Core.Routing.Pipeline;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Constants;
using Ericsson.Website.Plugins.MetadataGeneratorAddOn.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Initialization
{
    [ServiceConfiguration(typeof(IPartialRouter))]
    public class MetadataEditablePartialRouter : IPartialRouter<PublicContentPage, PageData>, IPartialRouter
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IContentRepository _contentRepository;
        private readonly IContentVersionRepository _contentVersionRepository;

        public MetadataEditablePartialRouter(IHttpContextAccessor contextAccessor, IContentRepository contentRepository, IContentVersionRepository contentVersionRepository)
        {
            _contextAccessor = contextAccessor;
            _contentRepository = contentRepository;
            _contentVersionRepository = contentVersionRepository;
        }
        public object RoutePartial(PublicContentPage content, UrlResolverContext segmentContext)
        {
            try
            {
                if (segmentContext?.RemainingSegments.ToString()?.Contains(MetadataConfigConstants.MetadataPartialRouteSegment, StringComparison.OrdinalIgnoreCase) != true)
                {
                    return null;
                }

                var previewContentSegment = segmentContext.GetNextSegment(segmentContext.RemainingSegments);
                while (!previewContentSegment.Remaining.IsEmpty)
                {
                    previewContentSegment = segmentContext.GetNextSegment(previewContentSegment.Remaining);
                }
                if (_contextAccessor?.HttpContext == null || previewContentSegment.Next.IsEmpty || !ContentReference.TryParse(previewContentSegment.Next.ToString(), out var contentLinkId))
                {
                    return null;
                }

                _contextAccessor.HttpContext.Items[RoutingConstants.ContextModeKey] = ContextMode.Edit;
                var specialLanguage = _contextAccessor.HttpContext.Request
                    .Query[MetadataConfigConstants.MetadataPartialRouteBlockLanguageParam].FirstOrDefault();

                var specialItemNeedPreview = _contextAccessor.HttpContext.Request
                    .Query[MetadataConfigConstants.MetadataSpecialBlockParam].FirstOrDefault();

                if (string.IsNullOrWhiteSpace(specialLanguage))
                {
                    specialLanguage = segmentContext.RequestedLanguage.Name;
                }

                var previewContent =
                    contentLinkId.GetLatestVersionOfContent<PublicContentPage>(specialLanguage, _contentRepository,
                        _contentVersionRepository);

                segmentContext.RemainingSegments = previewContentSegment.Remaining;
                segmentContext.RouteValues[RoutingConstants.ContentLinkKey] = previewContent.ContentLink;

                var metadataConfigurationOptions =
                    _contextAccessor.HttpContext.RequestServices.GetInstance<MetadataConfigurationState>();

                if (metadataConfigurationOptions == null)
                {
                    return previewContent;
                }

                metadataConfigurationOptions.IsOnMetadataMode = true;
                metadataConfigurationOptions.ExposeListItem.Add(previewContent.ContentLink);

                if (ContentReference.TryParse(specialItemNeedPreview, out var spContentReference))
                {
                    var latestVersionOfBlock =
                        spContentReference.GetLatestContentReferenceVersion(specialLanguage, _contentVersionRepository);
                    metadataConfigurationOptions.ExposeListItem.Add(latestVersionOfBlock);
                }

                return previewContent;
            }
            catch (Exception e)
            {
                ServiceLocator.Current.GetInstance<IWebsiteLogger>().Error(e, "RoutePartial fail");
                var metadataConfigurationOptions =
                    _contextAccessor?.HttpContext?.RequestServices.GetInstance<MetadataConfigurationState>();
                if (metadataConfigurationOptions != null)
                {
                    metadataConfigurationOptions.IsOnMetadataMode = false;
                }

                return null;
            }
        }

        public PartialRouteData GetPartialVirtualPath(PageData content, UrlGeneratorContext urlGeneratorContext)
        {
            return new PartialRouteData();
        }
    }
}
