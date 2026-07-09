using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Drawing;
using EPiServer.Core;
using Ericsson.Core.Models.Pages;

namespace Ericsson.Core.Schedulers.Cision.Interfaces
{
    /// <summary>
    /// Interface for press release search helper class. Implementation of this interface should provide methods to search for existing press release pages in CMS base on start publish date and language.
    /// </summary>
    public interface IPressReleaseSearchHelper
    {
        /// <summary>
        /// Searches the press release pages by publish date & language.
        /// </summary>
        /// <param name="container">The container.</param>
        /// <param name="startImportDateUtc">The start import date UTC.</param>
        /// <returns></returns>
        List<PressReleasePage> SearchPressReleasePages(ContentReference container,
            DateTime startImportDateUtc);

        /// <summary>
        /// Get press release pages by id
        /// </summary>
        /// <param name="container">The container of press release pages</param>
        /// <param name="id">Imported id of press release</param>
        /// <param name="language">Current imported language</param>
        /// <returns></returns>
        List<PressReleasePage> GetPressReleasePages(ContentReference container, string id, string language);
    }
}
