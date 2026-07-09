using System.Collections.Concurrent;
using System.Collections.Generic;
using EPiServer.Core;
using Ericsson.Core.Schedulers.Marketplace.Models.Service;

namespace Ericsson.Core.Schedulers.Marketplace.Interfaces
{
    public interface IMarketplaceCompanyDeleteHelper
    {
        /// <summary>
        /// Delete all inactive partners page that already existed.
        /// </summary>
        /// <param name="partners">The list of inactive partners.</param>
        /// <param name="partnerContainer">The container where the partner pages are stored.</param>
        /// <param name="deletedPages">The concurrent queue to store the names of the deleted pages.</param>
        /// <param name="errors">The concurrent queue to store any errors encountered during deletion.</param>
        void DeleteInactiveCompanyPages(List<Partner> partners, ContentReference partnerContainer,
            ConcurrentQueue<string> deletedPages, ConcurrentQueue<string> errors);
    }
}