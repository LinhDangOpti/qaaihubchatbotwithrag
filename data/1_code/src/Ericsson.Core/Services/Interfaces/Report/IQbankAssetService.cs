using System;
using Ericsson.Core.Models.Reports.QbankAssets;

namespace Ericsson.Core.Services.Interfaces.Report;

public interface IQbankAssetService
{
    QbankContentWithReferenceResult GetQbankMediaWithContentRef(DateTime? startDate, DateTime? endDate, int rootId,
        string publishedBy = null, string language = null, int pageNumber = 1, int pageSize = 20);
}