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
    public class RecentlyChangedContentWriteRepository : RecentlyChangedContentBaseRepository, IRecentlyChangedContentWriteRepository
    {
        public async Task<IList<RecentlyChangedContent>?> AddChangedContentsAsync(IList<RecentlyChangedContent> addContents, CancellationToken cancellationToken = default)
        {
            try
            {
                await RecentlyPublishedContents.AddRangeAsync(addContents, cancellationToken);
                await Context.SaveChangesAsync(cancellationToken);
                return addContents;

            }
            catch (Exception e)
            {
                Logger.Error($"add published content fail {addContents}", e);
                return null;
            }
        }

        public async Task<RecentlyChangedContent?> AddChangedContentAsync(RecentlyChangedContent addContent, CancellationToken cancellationToken = default)
        {
            try
            {
                var addedResult = await RecentlyPublishedContents.AddAsync(addContent, cancellationToken);
                await Context.SaveChangesAsync(cancellationToken);
                return addedResult.Entity;

            }
            catch (Exception e)
            {
                Logger.Error($"add published content fail {addContent}", e);
                return null;
            }
        }

        public async Task<int> RemoveChangedContentsAsync(ICollection<long> deleteIds,
            CancellationToken cancellationToken = default)
        {
            if (!deleteIds.Any())
            {
                return 0;
            }

            try
            {
                var existingContents = await RecentlyPublishedContents.Where(item => deleteIds.Contains(item.Id))
                    .ToListAsync(cancellationToken: cancellationToken);
                if (!existingContents.Any())
                {
                    return 0;
                }

                RecentlyPublishedContents.RemoveRange(existingContents);
                return await Context.SaveChangesAsync(cancellationToken);

            }
            catch (Exception e)
            {
                Logger.Error("remove published content fail", e);
                return -1;
            }
        }

        public async Task<int> RemoveChangedContentsAsync(DateTime? from = null, DateTime? to = null, ContentEventType? contentEventType = null, ContentDeviceType? contentDeviceType = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = BuildQueries(from, to, contentEventType, contentDeviceType);
                var existingContents = await query.ToListAsync(cancellationToken: cancellationToken);
                return await RemoveContents(existingContents, cancellationToken);

            }
            catch (Exception e)
            {
                Logger.Error("remove published content fail", e);
                return -1;
            }

        }

        public async Task<int> RemoveChangedContentsAsync(Expression<Func<RecentlyChangedContent, bool>> filterFunc,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var existingContents = await RecentlyPublishedContents.Where(filterFunc).ToListAsync(cancellationToken: cancellationToken);
                return await RemoveContents(existingContents, cancellationToken);

            }
            catch (Exception e)
            {
                Logger.Error("remove published content fail", e);
                return -1;
            }
        }

        private Task<int> RemoveContents(List<RecentlyChangedContent> recentlyChangedContents, CancellationToken cancellationToken)
        {
            if (!recentlyChangedContents.Any())
            {
                return Task.FromResult(0);
            }

            RecentlyPublishedContents.RemoveRange(recentlyChangedContents);
            return Context.SaveChangesAsync(cancellationToken);
        }

    }
}
