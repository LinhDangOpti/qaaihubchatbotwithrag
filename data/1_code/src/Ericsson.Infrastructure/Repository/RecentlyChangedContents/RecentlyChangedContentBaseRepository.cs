#nullable enable
using System;
using System.Linq;
using EPiServer.Logging;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Entities;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository.RecentlyChangedContents
{
    public class RecentlyChangedContentBaseRepository
    {
        protected readonly ILogger Logger = LogManager.GetLogger(typeof(RecentlyChangedContentBaseRepository));
        protected readonly EriDbContext Context;

        public RecentlyChangedContentBaseRepository()
        {
            Context = ServiceLocator.Current.GetInstance<EriDbContext>();
        }

        protected DbSet<RecentlyChangedContent> RecentlyPublishedContents => Context.RecentlyChangedContents;

        protected IQueryable<RecentlyChangedContent> BuildQueries(DateTime? from = null, DateTime? to = null, ContentEventType? contentEventType = null,
            ContentDeviceType? contentDeviceType = null, string? languageCode = null, string? editBy = null, string? contentId = null)
        {
            IQueryable<RecentlyChangedContent> query = RecentlyPublishedContents;
            if (from.HasValue)
            {
                query = query.Where(e => from < e.CreatedAtUtc);
            }

            if (to.HasValue)
            {
                query = query.Where(e => e.CreatedAtUtc < to);
            }

            if (contentDeviceType.HasValue)
            {
                query = query.Where(e => e.TriggerDevice == contentDeviceType);
            }

            if (contentEventType.HasValue)
            {
                query = query.Where(e => e.ContentEventType == contentEventType);
            }

            if (!string.IsNullOrWhiteSpace(languageCode))
            {
                query = query.Where(e => e.LanguageCode == languageCode);
            }

            if (!string.IsNullOrWhiteSpace(editBy))
            {
                query = query.Where(e => e.EditBy == editBy);
            }

            if (!string.IsNullOrWhiteSpace(contentId))
            {
                query = query.Where(e => e.ContentId == contentId);
            }

            return query;
        }
    }
}
