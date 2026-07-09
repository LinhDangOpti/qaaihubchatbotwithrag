using System;
using Ericsson.Core.Models.Dds;

namespace Ericsson.Core.Schedulers.ContentMailOwnerJobs.Services
{
    /// <summary>
    /// Create content mail service 
    /// </summary>
    public class ContentOwnerMailFactory
    {
        /// <summary>
        /// Create content mail service from content mail setting mode
        /// </summary>
        /// <param name="contentOwnerMailDds">Content mail settings</param>
        /// <returns>Corresponding service with setting job mode</returns>
        /// <exception cref="NotImplementedException"></exception>
        public static IContentOwnerMailService GetService(ContentOwnerMailDds contentOwnerMailDds)
        {
            switch (contentOwnerMailDds.JobMode)
            {
                case JobMode.Switch:
                    return new SwitchMailOwnerService(contentOwnerMailDds);
                case JobMode.Add:
                    return new AddMailOwnerService(contentOwnerMailDds);
                default:
                    throw new NotImplementedException();
            }
        }
    }
}