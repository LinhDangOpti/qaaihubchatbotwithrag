using System;
using EPiServer.DataAbstraction;
using EPiServer.PlugIn;

namespace Ericsson.Core.Schedulers.Cision.Jobs
{
    /// <summary>
    /// This schedule job imports press release items from Cision which had been published during last 7 days.
    /// </summary>
    /// <seealso cref="Ericsson.Core.Schedulers.Cision.Jobs.CisionImportBaseJob" />
    [ScheduledPlugIn(DisplayName = "Cision import",
        LanguagePath = "/admin/databasejob/cisionimport",
        Description =
            "Imports 'Press Releases' from Cision. This schedule job imports press release items which had been published during last 7 days.",
        SortIndex = 1, IntervalType = ScheduledIntervalType.Days, IntervalLength = 1, DefaultEnabled = true)]
    public class CisionImportJob : CisionImportBaseJob
    {
        public CisionImportJob()
        {
            ImportStartDate = DateTime.UtcNow.AddDays(-7);
        }
    }
}