using Ericsson.Core.Models.Pages;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Ericsson.Core.Schedulers.Cision.Interfaces
{
    /// <summary>
    /// Interface for cision import helper class. Implementation of this interface should provide methods to import press releases from all Cision feeds configured in Admin plugin.
    /// </summary>
    public interface ICisionImportHelper
    {
        /// <summary>
        /// Imports press release from from all cision feeds configured in Cision Admin config plugin.
        /// Only press releases published after the start date parameter are imported.
        /// </summary>
        /// <param name="startDateUtc">The start date UTC.</param>
        /// <param name="cancellationTokenSource">The cancellation token source.</param>
        /// <param name="onStatusChanged">The on status changed.</param>
        /// <param name="exportedPages">The exported pages.</param>
        /// <param name="errors">The errors.</param>
        /// <param name="deletedPages">The deleted pages.</param>
        /// <param name="importedPressReleasePages">The imported press release pages.</param>
        void ImportFromCision(DateTime startDateUtc, CancellationTokenSource cancellationTokenSource,
            Action<string> onStatusChanged, ConcurrentQueue<string> exportedPages,
            ConcurrentQueue<string> errors, ConcurrentQueue<string> deletedPages,
            ConcurrentBag<PressReleasePage> importedPressReleasePages);
    }
}
