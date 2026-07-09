using System;
using System.Data;
using System.Linq;
using EPiServer.Core;
using EPiServer.Data.Providers;
using EPiServer.DataAbstraction;
using EPiServer.Editor;
using Ericsson.Core.Models.Reports.QbankAssets;
using Ericsson.Core.Services.Interfaces.Report;
using Microsoft.Data.SqlClient;

namespace Ericsson.Core.Services.Implementations.Report;

public class QbankAssetService : IQbankAssetService
{
    private readonly IDatabaseExecutorFactory _databaseExecutorFactory;
    private readonly IContentTypeRepository _contentTypeRepository;

    public QbankAssetService(IDatabaseExecutorFactory databaseExecutorFactory,
        IContentTypeRepository contentTypeRepository)
    {
        _databaseExecutorFactory = databaseExecutorFactory;
        _contentTypeRepository = contentTypeRepository;
    }

    public QbankContentWithReferenceResult GetQbankMediaWithContentRef(DateTime? startDate, DateTime? endDate,
        int rootId, string publishedBy = null, string language = null, int pageNumber = 1, int pageSize = 20)
    {
        var contentTypesDictionary = _contentTypeRepository.List().ToDictionary(ct => ct.ID, ct => ct.LocalizedName);
        var executor = _databaseExecutorFactory.CreateDefaultHandler();
        var result = new QbankContentWithReferenceResult();

        executor.Execute(() =>
        {
            // Get Qbank content id, root content id and start publish date from store procedure
            using var command = executor.CreateCommand(Global.StoreProcedureNames.GetQbankContentWithReference,
                CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();

            // Input parameters
            if (startDate != null)
            {
                var fromParam = command.CreateParameter();
                fromParam.ParameterName = "@StartDate";
                fromParam.Value = startDate;
                fromParam.DbType = DbType.DateTime;
                command.Parameters.Add(fromParam);
            }

            if (endDate != null)
            {
                var toParam = command.CreateParameter();
                toParam.ParameterName = "@EndDate";
                toParam.Value = endDate;
                toParam.DbType = DbType.DateTime;
                command.Parameters.Add(toParam);
            }

            var rootContentId = command.CreateParameter();
            rootContentId.ParameterName = "@ParentId";
            rootContentId.Value = rootId;
            rootContentId.DbType = DbType.Int32;
            command.Parameters.Add(rootContentId);

            var pageNumberParam = command.CreateParameter();
            pageNumberParam.ParameterName = "@PageNumber";
            pageNumberParam.Value = pageNumber;
            pageNumberParam.DbType = DbType.Int32;
            command.Parameters.Add(pageNumberParam);

            var pageSizeParam = command.CreateParameter();
            pageSizeParam.ParameterName = "@PageSize";
            pageSizeParam.Value = pageSize;
            pageSizeParam.DbType = DbType.Int32;
            command.Parameters.Add(pageSizeParam);

            if (!string.IsNullOrEmpty(language))
            {
                var languageParam = command.CreateParameter();
                languageParam.ParameterName = "@Language";
                languageParam.Value = language;
                languageParam.DbType = DbType.String;
                command.Parameters.Add(languageParam);
            }

            if (publishedBy != null)
            {
                var publishedByParam = command.CreateParameter();
                publishedByParam.ParameterName = "@PublishedBy";
                publishedByParam.Value = publishedBy;
                publishedByParam.DbType = DbType.String;
                command.Parameters.Add(publishedByParam);
            }

            using var dataReader = command.ExecuteReader();

            while (dataReader.Read())
            {
                if (dataReader.HasRows && result.TotalCount == 0)
                {
                    result.TotalCount = dataReader.GetInt32("TotalRowCount");
                }

                var refContentId = dataReader.GetInt32("RefContentId");
                var qbankContentId = dataReader.GetInt32("QbankContentId");
                var refContentTypeId = dataReader.GetInt32("RefContentTypeId");
                var refContentLanguage = dataReader.GetString("RefContentLanguage");
                result.QbankContentWithReferences.Add(new QbankContentWithReference()
                {
                    QbankContentId = qbankContentId,
                    RefContentId = refContentId,
                    QbankId = dataReader.GetInt32("QbankId"),
                    ChangedBy = dataReader.GetString("ChangedBy"),
                    Language = refContentLanguage,
                    LastChanged = dataReader.GetDateTime("LastChanged"),
                    QbankUrl = PageEditing.GetEditUrl(new ContentReference(qbankContentId)),
                    SourceUrl = PageEditing.GetEditUrlForLanguage(new ContentReference(refContentId),
                        refContentLanguage),
                    TypeName = contentTypesDictionary.TryGetValue(refContentTypeId, out var contentTypeName)
                        ? contentTypeName
                        : string.Empty
                });
            }
        });
        return result;
    }
}