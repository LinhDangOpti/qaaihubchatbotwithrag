using System.Data;
using System.Net;
using EPiServer.Data;
using EPiServer.Data.Providers.Internal;
using EPiServer.DataAbstraction;
using EPiServer.Scheduler;
using EPiServer.ServiceLocation;
using Ericsson.Application.Contracts.DatabaseExecutor;
using Ericsson.Application.Contracts.DatabaseExecutor.KalturaVideo;
using Ericsson.Application.Contracts.DatabaseExecutor.LinkStatus;
using Ericsson.Application.Contracts.DatabaseExecutor.MediaData;
using Ericsson.Application.Contracts.DatabaseExecutor.OrphanPages;
using Ericsson.Application.Contracts.DatabaseExecutor.ReferencedContentResolver;
using Ericsson.Application.Contracts.DatabaseExecutor.ScheduledJobLog;
using Ericsson.Application.Contracts.Dtos;
using Microsoft.Data.SqlClient;

namespace Ericsson.Application.DatabaseExecutor;

public class DatabaseExecutorService : IDatabaseExecutorService
{
    // private readonly IDatabaseExecutor databaseExecutor;
    private readonly DatabaseDateTimeHandler _dateTimeHandler;

    public DatabaseExecutorService(
        IDatabaseExecutor databaseExecutor, 
        DatabaseDateTimeHandler dateTimeHandler)
    {
        //databaseExecutor = databaseExecutor;
        _dateTimeHandler = dateTimeHandler;
    }

    public List<KalturaVideoDto> GetAllKalturaVideos()
    {
        var result = new List<KalturaVideoDto>();
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetVideoWithKalturaId, CommandType.StoredProcedure);
            command.CommandTimeout = 300;
		    
            using var dataReader = command.ExecuteReader();
        
            while (dataReader.Read())
            {
                if (int.TryParse(dataReader["ContentId"].ToString(), out var contentId))
                {
                    result.Add(new KalturaVideoDto
                    {
                        ContentId = contentId,
                        ContentTypeName = dataReader["ContentTypeName"].ToString(),
                        LongString = dataReader["LongString"].ToString()
                    });
                }
            }
        });
        
        return result;
    }

    public List<ScheduledJobLogDto> GetFailedJobs(DateTime from, DateTime to)
    {
        var results = new List<ScheduledJobLogDto>();
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            // 1 is Success and 3 is Cancel - refer to EPiServer.DataAbstraction.ScheduledJobExecutionStatus for more detail
            // ignore job that run successfully in the last times
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetFailedJobs, CommandType.StoredProcedure);
            
            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Add parameters
            var fromParam = command.CreateParameter();
            fromParam.ParameterName = "@FromDate";
            fromParam.Value = from;
            fromParam.DbType = DbType.DateTime;
            command.Parameters.Add(fromParam);

            var toParam = command.CreateParameter();
            toParam.ParameterName = "@ToDate";
            toParam.Value = to;
            toParam.DbType = DbType.DateTime;
            command.Parameters.Add(toParam);
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                var status = dataReader["Status"];
                var duration = dataReader["Duration"];
                var server = dataReader["Server"];
                var trigger = dataReader["Trigger"];
                results.Add(new ScheduledJobLogDto
                {
                    ScheduleJobName = dataReader.GetString("ScheduleJobName"),
                    ScheduleJobGuid = dataReader.GetGuid("ScheduleJobGuid"),
                    CompletedUtc = dataReader.GetDateTime("Exec"),
                    Message = dataReader.GetString("Text"),
                    Status = status != DBNull.Value
                        ? (ScheduledJobExecutionStatus)Convert.ToInt32(status)
                        : ScheduledJobExecutionStatus.Unknown,
                    Duration = duration != DBNull.Value
                        ? TimeSpan.FromTicks(Convert.ToInt64(duration))
                        : new TimeSpan?(),
                    Trigger = trigger != DBNull.Value
                        ? (ScheduledJobTrigger)Convert.ToInt32(trigger)
                        : ScheduledJobTrigger.Unknown,
                    Server = server != DBNull.Value ? Convert.ToString(server) : null
                });
            }
        });
        
        return results;
    }

    public DateTime GetLastSuccessfulJobExecutionTime(Guid jobId)
    {
        var lastSuccessTime = DateTime.UtcNow.AddMonths(-1);
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetLastSuccessTimeForScheduledJob, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create a parameter
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@ScheduledJobId";
            parameter.Value = jobId;
            parameter.DbType = DbType.Guid;
            command.Parameters.Add(parameter);
            
            using var dataReader = command.ExecuteReader();
            while (dataReader.Read())
            {
                lastSuccessTime = dataReader.GetDateTime("Exec");
            }
        });

        return lastSuccessTime;
    }

    public UnusedMediaDto GetUnusedReferenceMedia(string mediaTypeIds, int globalBlockFolderId, string? searchQuery= null, int pageNumber = 1, int pageSize = 10)
    {
        if(string.IsNullOrEmpty(mediaTypeIds) || globalBlockFolderId <= 0)
            return new UnusedMediaDto();

        var items = new List<UnusedMediaItemDto>();
        var totalRecords = 0;
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetUnusedReferenceMedia, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
        
            command.Parameters.Add(new SqlParameter("@MediaTypes", mediaTypeIds));
            command.Parameters.Add(new SqlParameter("@GlobalBlockFolderID", globalBlockFolderId));
            command.Parameters.Add(new SqlParameter("@SearchQuery", searchQuery));
            command.Parameters.Add(new SqlParameter("@PageNumber", pageNumber));
            command.Parameters.Add(new SqlParameter("@PageSize", pageSize));
        
            var totalRecordsParam = new SqlParameter("@TotalRecords", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(totalRecordsParam);
        
            using var dataReader = command.ExecuteReader();
            while (dataReader.Read())
            {
                items.Add(new UnusedMediaItemDto
                {
                    ContentId = int.Parse(dataReader["pkID"].ToString()),
                    Name = dataReader["Name"].ToString()
                });
            }
            dataReader.Close();
        
            totalRecords = (int)totalRecordsParam.Value;
        });
            
        return new UnusedMediaDto
        {
            Items = items,
            TotalRecords = totalRecords
        };
    }
    
    public PagedResultDto<SoftLinkDto> GetRecycleBrokenLinks(List<int> excludedIds, int skipCount = 0, int maxResults = 10)
    {
        var results = new PagedResultDto<SoftLinkDto>();
        var items = new List<SoftLinkDto>();
        var totalRecords = 0;
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.LinkStatusReportGetRecycleBrokenLinks, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@SkipCount", skipCount));
            command.Parameters.Add(new SqlParameter("@MaxResults", maxResults));
            if(excludedIds != null && excludedIds.Any())
                command.Parameters.Add(new SqlParameter("@ExcludePropertyIds", string.Join(',', excludedIds)));
            
            var totalRecordsParam = new SqlParameter("@TotalCount", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(totalRecordsParam);
            
            using var dataReader = command.ExecuteReader();
            while (dataReader.Read())
            {
                items.Add(new SoftLinkDto
                {
                    Id = long.Parse(dataReader["pkID"].ToString()),
                    OwnerContentId = int.Parse(dataReader["fkOwnerContentId"].ToString()),
                    LinkUrl = dataReader["LinkUrl"].ToString(),
                    LinkType = int.Parse(dataReader["LinkType"].ToString()),
                    OwnerLanguageId = dataReader["OwnerLanguageID"] == DBNull.Value ? null : int.Parse(dataReader["OwnerLanguageID"].ToString()),
                    ReferencedLanguageId = dataReader["ReferencedLanguageID"] == DBNull.Value ? null : int.Parse(dataReader["ReferencedLanguageID"].ToString()),
                    LastCheckedDate = _dateTimeHandler.ConvertFromDatabase(dataReader["LastCheckedDate"]),
                    FirstDateBroken = _dateTimeHandler.ConvertFromDatabase(dataReader["LastCheckedDate"]),
                    HttpStatusCode = dataReader["HttpStatusCode"] == DBNull.Value ? null : (HttpStatusCode)dataReader["HttpStatusCode"],
                    LinkStatus = dataReader["LinkStatus"] == DBNull.Value ? null : (WebExceptionStatus)dataReader["LinkStatus"],
                    OwnerPropertyDefinitionId = dataReader["fkOwnerPropertyDefinitionID"] == DBNull.Value ? null : int.Parse(dataReader["fkOwnerPropertyDefinitionID"].ToString()),
                });
            }
            
            dataReader.Close();
            
            totalRecords = (int)totalRecordsParam.Value;
        });

        results.Items = items;
        results.TotalCount = totalRecords;
        
        return results;
    }

    public PagedResultDto<SoftLinkDto> GetBrokenLinks(BrokenLinkListFilterDto input)
    {
        var results = new PagedResultDto<SoftLinkDto>();
        var items = new List<SoftLinkDto>();
        var totalRecords = 0;
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.LinkStatusReportGetBrokenLinks, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@RootPageId", input.RootPageId));
            command.Parameters.Add(new SqlParameter("@SearchText", input.SearchText));
            command.Parameters.Add(new SqlParameter("@HttpStatusCode", input.HttpStatusCode));
            command.Parameters.Add(new SqlParameter("@BrokenSinceStartDate", input.BrokenSinceStartDate));
            command.Parameters.Add(new SqlParameter("@BrokenSinceEndDate", input.BrokenSinceEndDate));
            command.Parameters.Add(new SqlParameter("@LastCheckedStartDate", input.LastCheckedStartDate));
            command.Parameters.Add(new SqlParameter("@LastCheckedEndDate", input.LastCheckedEndDate));
            command.Parameters.Add(new SqlParameter("@SkipCount", input.SkipCount));
            command.Parameters.Add(new SqlParameter("@MaxResults", input.MaxResultCount));
            
            if(input.ExcludedPropertyIds.Any())
                command.Parameters.Add(new SqlParameter("@ExcludedPropertyIds", string.Join(',', input.ExcludedPropertyIds)));
            
            var totalRecordsParam = new SqlParameter("@TotalCount", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(totalRecordsParam);
            
            using var dataReader = command.ExecuteReader();
            while (dataReader.Read())
            {
                items.Add(new SoftLinkDto
                {
                    Id = long.Parse(dataReader["pkID"].ToString()),
                    OwnerContentId = int.Parse(dataReader["fkOwnerContentId"].ToString()),
                    LinkUrl = dataReader["LinkUrl"].ToString(),
                    LinkType = int.Parse(dataReader["LinkType"].ToString()),
                    OwnerLanguageId = dataReader["OwnerLanguageID"] == DBNull.Value ? null : int.Parse(dataReader["OwnerLanguageID"].ToString()),
                    ReferencedLanguageId = dataReader["ReferencedLanguageID"] == DBNull.Value ? null : int.Parse(dataReader["ReferencedLanguageID"].ToString()),
                    LastCheckedDate = _dateTimeHandler.ConvertFromDatabase(dataReader["LastCheckedDate"]),
                    FirstDateBroken = _dateTimeHandler.ConvertFromDatabase(dataReader["LastCheckedDate"]),
                    HttpStatusCode = dataReader["HttpStatusCode"] == DBNull.Value ? null : (HttpStatusCode)dataReader["HttpStatusCode"],
                    LinkStatus = dataReader["LinkStatus"] == DBNull.Value ? null : (WebExceptionStatus)dataReader["LinkStatus"],
                    OwnerPropertyDefinitionId = dataReader["fkOwnerPropertyDefinitionID"] == DBNull.Value ? null : int.Parse(dataReader["fkOwnerPropertyDefinitionID"].ToString()),
                });
            }
            
            dataReader.Close();
            
            totalRecords = (int)totalRecordsParam.Value;
        });

        results.Items = items;
        results.TotalCount = totalRecords;
        
        return results;
    }

    public List<BrokenLinkContentReferenceDto> GetContentReferencesForBrokenLinks(string brokenLink, int rootPageId)
    {
        var results = new List<BrokenLinkContentReferenceDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.LinkStatusReportGetContentRefForBrokenLinks, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@BrokenLink", brokenLink));
            command.Parameters.Add(new SqlParameter("@RootPageId", rootPageId));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new BrokenLinkContentReferenceDto
                {
                    OwnerContentId = int.Parse(dataReader["fkOwnerContentID"].ToString()),
                    OwnerLanguageId = int.Parse(dataReader["OwnerLanguageID"].ToString()),
                });
            }
        });

        return results;
    }

    public List<int> GetAllHttpStatusCode()
    {
        var results = new List<int>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.LinkStatusReportGetHttpStatusCode, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(dataReader["HttpStatusCode"] == DBNull.Value ? 0 : (int)dataReader["HttpStatusCode"]);
            }
        });

        return results;
    }

    public int DeleteEricssonLog(long[] ids)
    {
        var rowAffected = 0;

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.EricssonLogDeleteList, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            var idsParameter = string.Join(",", ids);
            command.Parameters.Add(new SqlParameter("@Ids", idsParameter));
            
            rowAffected = command.ExecuteNonQuery();
            
        });

        return rowAffected;
    }

    public bool DeletePrioritizedLandingPages(DataTable data)
    {
        var rowAffected = 0;
        
        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.PrioritizedLandingPagesDeletePage, CommandType.StoredProcedure);

            SqlParameter pagesToBeRemovedParam = new()
            {
                ParameterName = "@pagesToBeRemoved",
                TypeName = "eri.udt_ContentReferenceTable",
                SqlDbType = SqlDbType.Structured,
                Value = data,
            };
            
            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(pagesToBeRemovedParam);
            
            rowAffected = command.ExecuteNonQuery();
        });
        
        return rowAffected > 0;
    }

    public List<ContentSoftLinkDto> GetReferencesInContentSoftLinkByExternalUrl(string url, int? rootId)
    {
        var results = new List<ContentSoftLinkDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetReferencesInContentSoftLinkByExternalUrl, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@queryUrl", url));
            if(rootId != null)
                command.Parameters.Add(new SqlParameter("@rootId", rootId));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new ContentSoftLinkDto
                {
                    ContentId = dataReader.GetInt32("ContentId"),
                    WorkContentId = dataReader.GetInt32("WorkContentId"),
                    LanguageBranchId = dataReader.GetInt32("LanguageBranchId"),
                    LinkURL = dataReader.GetString("Value")
                });
            }
        });

        return results;
    }

    public List<ContentSoftLinkDto> GetReferencesInContentPropertyByExternalUrl(string url, int? rootId, List<int> propertyTypeIds)
    {
        var results = new List<ContentSoftLinkDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetReferencesInContentPropertyByExternalUrl, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            var propertyTypes = new DataTable();
            propertyTypes.Columns.Add("ContentId", typeof(int));
            propertyTypes.Columns.Add("ContentLanguage", typeof(string));
            foreach (var id in propertyTypeIds.Select(t => t))
                propertyTypes.Rows.Add(id, "en");
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@queryUrl", url));
            command.Parameters.Add(new SqlParameter("@PropertyTypeList", propertyTypes));
            if(rootId != null)
                command.Parameters.Add(new SqlParameter("@rootId", rootId));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new ContentSoftLinkDto
                {
                    ContentId = dataReader.GetInt32("ContentId"),
                    WorkContentId = dataReader.GetInt32("WorkContentId"),
                    LanguageBranchId = dataReader.GetInt32("LanguageBranchId"),
                    LinkURL = dataReader.GetString("Value")
                });
            }
        });

        return results;
    }
    
    public List<ContentSoftLinkDto> GetRelatedInformationInPropertyList(Guid contentPropertyId, List<int> propertyDefinitionIds)
    {
        var results = new List<ContentSoftLinkDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.GetRelatedInformationInPropertyList, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@ContentPropertyId", contentPropertyId));
            command.Parameters.Add(new SqlParameter("@PropertyDefinitionIds", string.Join(",", propertyDefinitionIds)));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new ContentSoftLinkDto
                {
                    ContentId = dataReader.GetInt32("fkContentID"),
                    LanguageBranchId = dataReader.GetInt32("fkLanguageBranchID"),
                    Name = dataReader.GetString("name")
                });
            }
        });

        return results;
    }

    public List<ReferenceInformationDto> GetReferencesToContentInSoftLinkForEriRelatedLinkService(string? rootPath, IList<int>? contentTypeIds)
    {
        var results = new List<ReferenceInformationDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.EriRelatedLinkServiceGetReferencesToContentInSoftLink, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@RootPath", rootPath));
            command.Parameters.Add(new SqlParameter("@ContentTypeIds", contentTypeIds != null ? string.Join(",", contentTypeIds) : null));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new ReferenceInformationDto
                {
                    OwnerId = (int)dataReader["OwnerID"],
                    OwnerLanguageId = dataReader["OwnerLanguageID"] != DBNull.Value ? (int?)dataReader["OwnerLanguageID"] : null,
                    ReferenceId = dataReader["ReferencedID"] != DBNull.Value ? (int?)dataReader["ReferencedID"] : null,
                    ReferencedLanguageId = dataReader["ReferencedLanguageID"] != DBNull.Value ? (int?)dataReader["ReferencedLanguageID"] : null,
                    OwnerName = dataReader["OwnerName"] != DBNull.Value ? dataReader["OwnerName"].ToString() : null,
                    ReferencedName = dataReader["ReferencedName"] != DBNull.Value ? dataReader["ReferencedName"].ToString() : null,
                    ReferenceType = dataReader["ReferenceType"] != DBNull.Value ? (int?)dataReader["ReferenceType"] : null,
                    ReferencedGuid = dataReader["ReferencedGuid"] != DBNull.Value ? (Guid)dataReader["ReferencedGuid"] : Guid.Empty
                });
            }
        });

        return results;
    }

    public List<RelatedInfoDto> GetRelatedContentsInPropertyListsForEriRelatedLinkService(string? contentTreeStructure, IList<int>? contentTypeIds, IList<int>? propertyDefinitionIds)
    {
        var results = new List<RelatedInfoDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.EriRelatedLinkServiceGetRelatedContentsInPropertyLists, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@ContentTreeStructure", contentTreeStructure));
            command.Parameters.Add(new SqlParameter("@ContentTypesIds", contentTypeIds != null && contentTypeIds.Any()? string.Join(",", contentTypeIds) : null));
            command.Parameters.Add(new SqlParameter("@PropertyDefinitionIds", propertyDefinitionIds != null && propertyDefinitionIds.Any() ? string.Join(",", propertyDefinitionIds) : null));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new RelatedInfoDto
                {
                    LongString = (string)dataReader["LongString"],
                    ContentId = (int)dataReader["ContentId"],
                    WorkId = (int)dataReader["WorkId"],
                    PropertyDefinitionId = (int)dataReader["PropertyDefinitionID"],
                });
            }
        });
        
        return results;
    }

    public List<RelatedInfoDto> GetReferencesInPropertyListsForEriRelatedLinkService(int contentId, IList<int> propertyDefinitionIds)
    {
        var results = new List<RelatedInfoDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.EriRelatedLinkServiceGetReferencesInPropertyLists, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@ContentId", contentId));
            command.Parameters.Add(new SqlParameter("@PropertyDefinitionIds", propertyDefinitionIds != null && propertyDefinitionIds.Any() ? string.Join(",", propertyDefinitionIds) : null));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new RelatedInfoDto
                {
                    LongString = (string)dataReader["LongString"],
                });
            }
        });
        
        return results;
    }

    public List<ContentSummaryInfoDto> GetDescendantShortInfoForEriRelatedLinkService(string? rootPath, IList<int>? contentTypeIds)
    {
        var results = new List<ContentSummaryInfoDto>();

        var databaseExecutor = ServiceLocator.Current.GetInstance<IDatabaseExecutor>();
        
        databaseExecutor.Execute(() =>
        {
            using var command = databaseExecutor.CreateCommand(StoredProcedureNames.EriRelatedLinkServiceGetDescendantShortInfo, CommandType.StoredProcedure);

            // Clear parameters first to be safe
            command.Parameters.Clear();
            
            // Create parameters
            command.Parameters.Add(new SqlParameter("@ContentTreeStructure", rootPath));
            command.Parameters.Add(new SqlParameter("@ContentTypeIds", contentTypeIds != null ? string.Join(",", contentTypeIds) : null));
            
            using var dataReader = command.ExecuteReader();
            
            while (dataReader.Read())
            {
                results.Add(new ContentSummaryInfoDto
                {
                    ContentId = (int)dataReader["pkId"],
                    ContentGuid = (Guid)dataReader["ContentGUID"],
                    ContentTypeId = (int)dataReader["ContentTypeId"],
                });
            }
        });

        return results;
    }
}