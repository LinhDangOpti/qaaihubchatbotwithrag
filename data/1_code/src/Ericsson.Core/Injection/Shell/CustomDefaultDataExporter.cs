using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EPiServer.Cms.Shell.UI.Rest.Internal;
using EPiServer.Core.Transfer;
using EPiServer.Enterprise;
using EPiServer.Enterprise.Internal;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ericsson.Core.Injection.Shell;

/// <summary>
/// the default exporter will be run when copy page in cms
/// this custom data exporter use for copy single page scenario, which allow to intercept the default exporter and force it
/// not to copy whole its sub contents, by checking request include "IsSingleCopyMode" query
/// </summary>
public class CustomDefaultDataExporter : ExportImportBase, IDataExporter
{
    private readonly IDataExporter _dataExporter;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string IsSingleCopyMode = "IsSingleCopyMode";

    public CustomDefaultDataExporter(IDataExporter dataExporter, IHttpContextAccessor httpContextAccessor)
    {
        _dataExporter = dataExporter;
        _httpContextAccessor = httpContextAccessor;
    }


    public void Dispose()
    {
        _dataExporter.Dispose();
    }

    public ITransferLog Export(Stream stream, IEnumerable<ExportSource> sourceRoots, ExportOptions options)
    {
        var exportSources = sourceRoots?.ToList() ?? [];
        if (IsInSingleCopyMode(_httpContextAccessor.HttpContext))
        {
            foreach (var exportSource in exportSources)
            {
                exportSource.RecursiveLevel = 0;
            }
        }


        return _dataExporter.Export(stream, exportSources, options);
    }

    public IDictionary<string, IList> ExportableItems => _dataExporter.ExportableItems;
    public IExportStatus Status => _dataExporter.Status;

    public static void SetIsSingleCopyMode(ActionExecutingContext context)
    {
        if (context.Controller is not ContentStore)
        {
            return;
        }

        var httpContext = context.HttpContext;
        if (httpContext.Request.Query.ContainsKey(IsSingleCopyMode) != true)
        {
            return;
        }

        httpContext.Items[IsSingleCopyMode] = true;
    }

    public static bool IsInSingleCopyMode(HttpContext httpContext)
    {
        return httpContext?.Items.ContainsKey(IsSingleCopyMode) ?? false;
    }
}