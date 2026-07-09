using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using EPiServer;
using EPiServer.Cms.Shell;
using EPiServer.Core;
using EPiServer.Data.Entity;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Framework.Blobs;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using Ericsson.Core.Helpers;
using Ericsson.Core.Services.Interfaces.Logging;

namespace Ericsson.Core.Schedulers.MigrateFontSizeOfCounterTickerBlockJob;

/// <summary>
/// Migrate the old font size for counter ticker block
/// to apply new styling class
/// </summary>
[ScheduledPlugIn(
    GUID = "3F1C6E3E-8A74-4E28-9D3D-6B1B9C3E4F5A",
    DisplayName = "Migrate old font size for counter ticker block - customized",
    Description = "Migrate old font size for counter ticker block to apply the new styling classes")]
public class MigrateFontSizeOfCounterTickerBlockJob : ScheduledJobBase
{
    private readonly IContentRepository _contentRepository;
    private readonly IContentModelUsage _contentModelUsage;
    private readonly IPropertyDefinitionRepository _propertyDefinitionRepository;
    private readonly IBlobFactory _blobFactory;

    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly IWebsiteLogger _logger;

    private static readonly Guid JobGuid =
        new Guid("A7F2D9B4-3C68-4E1F-8D27-5B6A8C9E0F3D");

    public MigrateFontSizeOfCounterTickerBlockJob(IContentRepository contentRepository,
        IWebsiteLogger log,
        IBlobFactory blobFactory,
        IContentModelUsage contentModelUsage,
        IPropertyDefinitionRepository propertyDefinitionRepository)
    {
        IsStoppable = true;

        _cancellationTokenSource = new CancellationTokenSource();
        _contentModelUsage = contentModelUsage;
        _logger = log;

        _contentRepository = contentRepository;
        _propertyDefinitionRepository = propertyDefinitionRepository;
        _blobFactory = blobFactory;
    }

    /// <summary>
    /// Executes the operation to update for old data
    /// </summary>
    /// <returns>The message indicating the completion status of the update operation.</returns>
    public override string Execute()
    {
        try
        {
            OnStatusChanged("Starting update old data");

            var result = UpdateOldAnchorId();

            // Create CSV report for expired blocks
            var blob = WriteLog(result.Item2);

            return $"The job has been executed successfully.<br/>" +
                   $"Total data is updated: {result.Item1} - Download report here:  <a href='/extract-updated-counter-block/download-log?blobId={blob.ID}' target='_blank' rel='noopener'>Updated_data.csv</a>";
        }
        catch (Exception ex)
        {
            OnStatusChanged($"An error occurred: {ex.Message}.");
            _logger.Error(ex, "Update old anchor id");
            throw;
        }
    }

    private Blob WriteLog(string dataToExport)
    {
        try
        {
            var blobContainer = Blob.GetContainerIdentifier(JobGuid);
            var blob = _blobFactory.CreateBlob(blobContainer, ".csv");
            using var stream = blob.OpenWrite();
            var writer = new StreamWriter(stream);
            writer.WriteLine(dataToExport);
            writer.Flush();

            return blob;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Something went wrong");
            return default;
        }
    }

    /// <summary>
    /// Stops the execution of the job process.
    /// </summary>
    public override void Stop()
    {
        OnStatusChanged("Update is cancelled.");
        _cancellationTokenSource.Cancel();
        base.Stop();
    }

    /// <summary>
    /// Migrate the old heading size
    /// </summary>
    /// <returns>A string indicating the number of blocks updated
    /// or a message if no block were updated.</returns>
    private Tuple<int, string> UpdateOldAnchorId()
    {
        // Property id of Heading Size Field
        var headingSizePropertyId = 10214;

        var totalUpdatedBlocks = 0;
        var updatedData = new List<Tuple<int, string, string>>();
        var needUpdate = false;

        try
        {
            var propertyDefinition = _propertyDefinitionRepository.Load(headingSizePropertyId);

            // Load all content with specific property id (include lang versions 
            // only published version)
            var contentUsages =
                _contentModelUsage.ListContentWithPropertyDefinition(propertyDefinition, false, false);
            var allContentItems = _contentRepository
                .GetItems(contentUsages.Select(_ => _.ContentLink), CultureInfo.InvariantCulture)
                .Where(_ => ((IVersionable)_).Status is VersionStatus.Published);

            foreach (var contentItem in allContentItems)
            {
                var headingSize = contentItem.Property["HeadingSize"].Value.ToString();
                if (string.IsNullOrEmpty(headingSize)) continue;
                switch (headingSize)
                {
                    case "h1":
                        headingSize = "ft-fz-3";
                        needUpdate = true;
                        break;
                    case "h2":
                        headingSize = "ft-fz-4";
                        needUpdate = true;
                        break;
                    default:
                        needUpdate = false;
                        break;
                }

                if (!needUpdate) continue;
                var writableClone = (contentItem as IReadOnly).CreateWritableClone() as IContent;
                writableClone.Property["HeadingSize"].Value = headingSize;

                OnStatusChanged($"Updating page/block: {contentItem.Name} - {contentItem.ContentLink.ID}");
                _contentRepository.Save(writableClone, SaveAction.Patch, AccessLevel.NoAccess);

                totalUpdatedBlocks++;
                updatedData.Add(new Tuple<int, string, string>(
                    contentItem.ContentLink.ID,
                    contentItem.LanguageBranch(),
                    contentItem.Name));
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        return new Tuple<int, string>(totalUpdatedBlocks, ExportReportToCsv(updatedData));
    }

    private string ExportReportToCsv(List<Tuple<int, string, string>> updatedItems)
    {
        var exportTable = new DataTable();

        exportTable.Columns.Add("Content ID");
        exportTable.Columns.Add("Language");
        exportTable.Columns.Add("Content Name");

        foreach (var item in updatedItems)
        {
            var row = new object[] { item.Item1, item.Item2, item.Item3 };
            exportTable.Rows.Add(row);
        }

        return CsvHelper.ConvertDataTableToCsvString(exportTable);
    }
}