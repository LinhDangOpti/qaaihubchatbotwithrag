using EPiServer.Core;
using EPiServer.Web;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using Ericsson.Core.Business;

namespace Ericsson.Core.Schedulers.SiteMap.Helpers
{
    public interface ISitemapXmlGenerator
    {
        /// <summary>
        /// Verifies the sitemap settings (in Site Settings page) before sitemap generation.
        /// </summary>
        /// <returns></returns>
        bool VerifySettings(SiteSettingsPage siteSettingsPage);

        /// <summary>
        /// Generates the sitemap for single site.
        /// </summary>
        /// <param name="siteDefinition">The site definition.</param>
        /// <param name="siteSettingsPage">The site settings page.</param>
        Task<List<string>> GenerateSitemapForSingleSite(SiteDefinition siteDefinition,
            SiteSettingsPage siteSettingsPage);

        /// <summary>
        /// Generates the content of the sitemap_index.xml file.
        /// </summary>
        /// <returns></returns>
        XDocument GenerateSitemapIndexXmlContent(SiteDefinition siteDefinition, int numberOfSitemapFiles);

        /// <summary>
        /// Generates the XML content of the sitemap file.
        /// </summary>
        /// <returns></returns>
        XDocument GenerateSitemapXmlContent(SiteDefinition siteDefinition,
            IEnumerable<SitemapPageDetail> publicContentPages);

        /// <summary>
        /// Method to get sitemap index file from media library (sitemap-index.xml).
        /// </summary>
        /// <returns>List of manual sitemap files</returns>
        ContentReference GetSitemapIndexFileFromMedia(bool isExternalSitemap);

        /// Method to get sitemap file from media library.
        /// <summary>
        /// </summary>
        /// <returns>Content reference to sitemap.xml file</returns>
        ContentReference GetSitemapFileFromMedia(bool isExternalSitemap, bool isMarketplace = false);
        
        /// <summary>
        /// Method to get news-sitemap file from media library.
        /// </summary>
        /// <returns>Content reference to news-sitemap.xml file</returns>
        ContentReference GetSitemapFileFromMediaForNews();

        /// <summary>
        /// Gets a single sitemap file from media base on file id (without .xml extension). This method is used when the site has multiple sitemap files (sitemap-01.xml, etc).
        /// </summary>
        /// <param name="id">The file id (the increment number in file name).</param>
        /// <returns></returns>
        ContentReference GetSitemapFileFromMedia(string id, bool isExternalSitemap, bool isMarketplace = false);

        /// <summary>
        /// Delete all sitemap files (sitemap.xml, sitemap-{id}.xml, sitemap-index.xml) 
        /// </summary>
        /// <returns></returns>
        void DeleteAllSitemapFiles(ContentReference contentFolder);

        /// <summary>
        /// Saving sitemap file to media asset
        /// </summary>
        /// <param name="siteDefinition">The site definition.</param>
        /// <param name="containerFolder">The container folder.</param>
        /// <param name="fileName">file name</param>
        /// <param name="xDoc">The XML document.</param>
        /// <param name="isSitemapIndex">if set to <c>true</c> the file is sitemap index file.</param>
        /// <param name="multipleSitemapId">The multiple sitemap identifier (for sitemap-{id} file).</param>
        /// <param name="isMultipleSitemap">if set to <c>true</c> this site has multiple sitemap file.</param>
        /// <param name="sitemapType"></param>
        /// <returns></returns>
        ContentReference UploadSitemapFileToMediaLibrary(SiteDefinition siteDefinition,
            ContentReference containerFolder, string fileName, XDocument xDoc, bool isSitemapIndex = false,
            int multipleSitemapId = 0, bool isMultipleSitemap = false, SitemapType sitemapType = SitemapType.External);
        
        /// <summary>
        /// Signal method to stop the sitemap's XML generation process.
        /// </summary>
        void Stop();


    }
    
}
