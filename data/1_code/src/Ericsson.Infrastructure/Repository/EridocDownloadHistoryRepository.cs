using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Infrastructure.Repository
{
    /// <summary>
    /// Repository for Eridoc Download Service
    /// </summary>
    public class EridocDownloadHistoryRepository : IEridocDownloadHistoryRepository
    {
        private readonly EriDbContext _context;
        private readonly DbSet<EridocDownloadHistory> _dbSet;

        public EridocDownloadHistoryRepository(EriDbContext context)
        {
            _context = context;
            _dbSet = context.EridocDownloadHistory;
        }

        public async Task<EridocDownloadHistoryDataListModel> GetAsync(int pageSize, int startRec, string search)
        {
            EridocDownloadHistoryDataListModel model = new EridocDownloadHistoryDataListModel();

            IQueryable<EridocDownloadHistory> query;
            var filterRecords = 0;

            if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
            {
                query = _dbSet.AsQueryable()
                    .Where(i => i.Title.ToLower().Contains(search.ToLower()) || i.ObjectId.ToLower().Contains(search.ToLower()))
                    .OrderByDescending(i => i.CreatedAtUtc);
            }
            else
            {
                query = _dbSet.AsQueryable().OrderByDescending(i => i.CreatedAtUtc);
            }

            model.FilterRecords = await query.CountAsync();
            model.Data = await query.Skip(startRec).Take(pageSize).ToListAsync();
            model.TotalRecords = await _dbSet.AsAsyncEnumerable().CountAsync();

            return model;
        }

        public void Add(IEnumerable<EridocDownloadHistory> data)
        {
            _dbSet.AddRange(data.Select(x => new EridocDownloadHistory
            {
                Title = x.Title,
                ObjectId = x.ObjectId,
                DocumentNo = x.DocumentNo,
                Revision = x.Revision,
                ApprovedDate = x.ApprovedDate,
                PreparedDate = x.PreparedDate,
                DownloadedBy = x.DownloadedBy,
                Url = x.Url,
                CreatedAtUtc = DateTime.Now.ToUniversalTime(),
                FileName = x.FileName
            }));

            _context.SaveChanges();
        }

        public async Task<EridocDownloadHistory> GetByDocumentNumberAsync(string documentNo)
        {
            return await _dbSet.AsAsyncEnumerable()
                .Where(i => i.DocumentNo == documentNo)
                .OrderByDescending(i => i.CreatedAtUtc)
                .FirstOrDefaultAsync();
        }

        public async Task<List<EridocDownloadHistory>> GetByFileNamesAsync(List<string> fileNameList)
        {
            if (fileNameList == null || !fileNameList.Any())
                return null;

            return await _dbSet.AsAsyncEnumerable()
                .Where(i => fileNameList.Contains(i.FileName))
                .ToListAsync();
        }
    }
}