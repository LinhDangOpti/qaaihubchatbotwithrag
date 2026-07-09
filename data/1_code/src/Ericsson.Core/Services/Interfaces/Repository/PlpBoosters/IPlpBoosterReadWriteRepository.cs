using Ericsson.Core.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ericsson.Core.Services.Interfaces.Repository.PlpBoosters
{
    public interface IPlpBoosterReadWriteRepository
    {
        /// <summary>
        /// This method should does three things:<br/>
        /// 1. Mark old boosted record outdated.<br/>
        /// 2. Remove old un-boosted records.<br/>
        /// 3. Save records that do not exist in the database.
        /// </summary>
        /// <param name="contents">New pages uploaded from the excel</param>
        /// <returns>True if success.</returns>
        Task<bool> SaveNewUploadedRecordsAsync(IEnumerable<ContentReferenceWithLanguageBranch> contents);

        /// <summary>
        /// Update one row to <see cref="PrioritizedLandingPage"/> table, affect db immediately.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>True if success.</returns>
        Task<bool> UpdateSingleRowAsync(PrioritizedLandingPage entity);

        /// <summary>
        /// Remove one row to <see cref="PrioritizedLandingPage"/> table, affect db immediately.
        /// </summary>
        /// <param name="contentId"></param>
        /// <param name="contentLanguage"></param>
        /// <returns>True if success.</returns>
        bool Remove(IEnumerable<ContentReferenceWithLanguageBranch> contentReferences);

    }
}
