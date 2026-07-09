using System;
using System.Linq;
using System.Threading.Tasks;
using Advanced.CMS.ExternalReviews;
using Advanced.CMS.ExternalReviews.ReviewLinksRepository;
using Microsoft.AspNetCore.Http;

namespace Ericsson.Infrastructure.Middleware;

/// <summary>
/// Add visitor group to http context item
/// </summary>
public class AdvancedReviewsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ExternalReviewOptions _externalReviewOptions;
    private readonly IExternalReviewLinksRepository _externalReviewLinksRepository;

    public AdvancedReviewsMiddleware(RequestDelegate next,
        ExternalReviewOptions externalReviewOptions,
        IExternalReviewLinksRepository externalReviewLinksRepository)
    {
        _next = next;
        _externalReviewOptions = externalReviewOptions;
        _externalReviewLinksRepository = externalReviewLinksRepository;
    }

    public async Task Invoke(HttpContext context)
    {
        // is in external review context
        if (context.Request.Path != null && context.Request.Path.Value != null &&
            (context.Request.Path.Value.Contains(_externalReviewOptions.ContentPreviewUrl, StringComparison.CurrentCultureIgnoreCase) ||
             context.Request.Path.Value.Contains(_externalReviewOptions.ContentIframeEditUrlSegment, StringComparison.CurrentCultureIgnoreCase)))
        {
            string token = context.Request.Path.Value.Split("/").Last();

            if (!string.IsNullOrEmpty(token))
            {
                var externalReviewLink = _externalReviewLinksRepository.GetContentByToken(token);
                if (externalReviewLink is { VisitorGroups: not null })
                {
                    context.Items["ImpersonatedVisitorGroupsById"] = externalReviewLink.VisitorGroups;
                }
            }
        }

        await _next(context);
    }
}