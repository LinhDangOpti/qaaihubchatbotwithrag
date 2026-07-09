using EPiServer.Data;
using EPiServer.DataAccess;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.EpiQueries;
using Ericsson.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using EnumsNET;

namespace Ericsson.Infrastructure.Repository.PageQueries
{
    /// <summary>
    /// Used to get saved master page from database
    /// </summary>
    [ServiceConfiguration(typeof(IMasterPageQueryDb))]
    internal class MasterPageQueryDb : DataAccessBase, IMasterPageQueryDb
    {
        private readonly DatabaseDateTimeHandler _databaseDateTimeHandler;

        public MasterPageQueryDb(
          IDatabaseExecutor databaseHandler,
          DatabaseDateTimeHandler databaseDateTimeHandler)
          : base(databaseHandler)
        {
            _databaseDateTimeHandler = databaseDateTimeHandler;
        }

        public IEnumerable<MasterPageQueryResults> Get(MasterPageQuery query, out int totalRows)
        {
            var results = new List<MasterPageQueryResults>();
            var resultTotalRows = 0;
            Executor.Execute(() =>
            {
                using var command = CreateCommand("netEricssonMasterPageReport");
                command.Parameters.Add(CreateParameter("PageID", query.Root.ID));
                command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.PageSize), query.PageSize));
                command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.PageNumber), query.PageNumber));
                command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.SortColumn), query.SortColumn.ToString()));
                command.Parameters.Add(CreateParameter("SortDescending", query.SortDirection));
                command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.PageVersionFilter), query.PageVersionFilter.AsString()));
                if (query.StartDate.HasValue)
                {
                    command.Parameters.Add(CreateDateParameter(nameof(MasterPageQuery.StartDate), query.StartDate.Value));
                }

                if (query.StopDate.HasValue)
                {
                    command.Parameters.Add(CreateDateParameter(nameof(MasterPageQuery.StopDate), query.StopDate.Value));
                }

                if (!string.IsNullOrEmpty(query.ChangeByUserName))
                {
                    command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.ChangeByUserName), query.ChangeByUserName));
                }

                if (!string.IsNullOrEmpty(query.PublishedByName))
                {
                    command.Parameters.Add(CreateParameter(nameof(MasterPageQuery.PublishedByName), query.PublishedByName));
                }

                using var dataReader = command.ExecuteReader();
                while (dataReader.Read())
                {
                    // the first row always representing for total items in queries
                    var isTotalRow = dataReader.GetInt64("RowNumber") == -1;
                    if (isTotalRow)
                    {
                        resultTotalRows = dataReader.GetInt32("TotalRows");
                        continue;
                    }

                    // otherwise, add row from second row to list results
                    results.Add(new MasterPageQueryResults
                    {
                        LanguageId = dataReader.GetInt32(nameof(MasterPageQueryResults.LanguageId)),
                        PageId = dataReader.GetInt32(nameof(MasterPageQueryResults.PageId)),
                        RowNumber = dataReader.GetInt64(nameof(MasterPageQueryResults.RowNumber))
                    });
                }
            });
            totalRows = resultTotalRows;
            return results;
        }

        protected DbParameter CreateDateParameter(string name, DateTime date)
        {
            return CreateParameter(name, _databaseDateTimeHandler.ConvertToDatabase(date));
        }

    }
}
