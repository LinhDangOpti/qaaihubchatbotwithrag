#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using EPiServer.Logging;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces.Repository.RecentlyChangedContents;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Repository.RecentlyChangedContents
{
    public class RecentlyChangedContentReadRepository : RecentlyChangedContentBaseRepository, IRecentlyChangedContentReadRepository
    {

        public async Task<List<RecentlyChangedContent>> GetChangedContentsAsync(DateTime? from, DateTime? to, ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, string? languageCode = null, string? editBy = null, string? contentId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = BuildQueries(from, to, contentEventType, contentDeviceType, languageCode, editBy, contentId);
                var results = await query.ToListAsync(cancellationToken: cancellationToken);
                return results;
            }
            catch (Exception e)
            {
                Logger.Error("Get published contents error", e);
                return new List<RecentlyChangedContent>(0);
            }
        }

        public async Task<List<RecentlyChangedContent>> GetChangedContentsAsync(Expression<Func<RecentlyChangedContent, bool>> filter, CancellationToken cancellationToken = default)
        {
            try
            {
                var results = await RecentlyPublishedContents.Where(filter)
                    .ToListAsync(cancellationToken: cancellationToken);
                return results;
            }
            catch (Exception e)
            {
                Logger.Error("Get published contents error", e);
                return new List<RecentlyChangedContent>(0);
            }
        }


    }
}
