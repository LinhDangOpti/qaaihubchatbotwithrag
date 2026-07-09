using System.Collections.Generic;
using Ericsson.Core.Models.Entities;

namespace Ericsson.Core.Models.ViewModels.Entities
{
    public class EridocDownloadHistoryDataListModel
    {
        public List<EridocDownloadHistory> Data { get; set; }

        public int TotalRecords { get; set; }

        public int FilterRecords { get; set; }
    }
}