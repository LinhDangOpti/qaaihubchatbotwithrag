using System.Collections.Generic;
using EPiServer.Forms.EditView.Models.Internal;

namespace Ericsson.Website.Plugins.SelectionElementBlockSorting.ViewModels
{
    public class SortingResultModel
    {
        public IEnumerable<OptionItem> OldList { get; set; }

        public IEnumerable<OptionItem> NewList { get; set; }
    }
}