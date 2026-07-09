#nullable enable
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.Repository.PlpBoosters;
using Ericsson.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Ericsson.Application.Contracts.DatabaseExecutor;

namespace Ericsson.Infrastructure.Repository
{
    public class PlpBoosterReadWriteRepository : IPlpBoosterReadWriteRepository
    {
        private readonly ILogger<PlpBoosterReadWriteRepository> _logger;
        private readonly EriDbContext _dbContext;
        private readonly IDatabaseExecutorService _databaseExecutorService;

        public PlpBoosterReadWriteRepository(
            ILogger<PlpBoosterReadWriteRepository> logger,
            EriDbContext dbContext, IDatabaseExecutorService databaseExecutorService)
        {
            _logger = logger;
            _dbContext = dbContext;
            _databaseExecutorService = databaseExecutorService;
        }

        /// <inheritdoc/>
        public async Task<bool> SaveNewUploadedRecordsAsync(IEnumerable<ContentReferenceWithLanguageBranch> contents)
        {
            SqlParameter newPagesParam = new()
            {
                ParameterName = "@newPages",
                TypeName = "eri.udt_ContentReferenceTable",
                SqlDbType = SqlDbType.Structured,
                Value = ToDataTable(contents),
            };
            try
            {
                await _dbContext.Database.ExecuteSqlRawAsync("exec sp_savePlpRecords @newPages", newPagesParam);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed when trying to save new plp data to db.");
                return false;
            }
        }

        private static DataTable ToDataTable(IEnumerable<ContentReferenceWithLanguageBranch> data)
        {
            DataTable dt = new();
            dt.Columns.Add("ContentId");
            dt.Columns.Add("ContentLanguage");
            foreach (ContentReferenceWithLanguageBranch content in data)
            {
                dt.Rows.Add(content.ContentId, content.CultureInfoName);
            }

            return dt;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateSingleRowAsync(PrioritizedLandingPage entity)
        {
            try
            {
                _dbContext.PrioritizedLandingPages.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
                int affectedRows = await _dbContext.SaveChangesAsync();
                return affectedRows == 1;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed when trying to save new plp row to db. Input: {Data}.", JsonConvert.SerializeObject(entity));
                return false;
            }
        }

        public bool Remove(IEnumerable<ContentReferenceWithLanguageBranch> contentReferences)
        {
            try
            {
                return _databaseExecutorService.DeletePrioritizedLandingPages(ToDataTable(contentReferences));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed when trying to save new plp data to db.");
                return false;
            }
        }
    }
}
