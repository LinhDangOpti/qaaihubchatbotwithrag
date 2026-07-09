using EPiServer.Cms.Shell.UI.Rest;
using EPiServer.Cms.Shell.UI.Rest.Models;
using EPiServer.Cms.Shell.UI.Rest.Models.Transforms;
using EPiServer.Cms.Shell.UI.Rest.Models.Transforms.Internal;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Web;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// This is a custom hack to make sure that Update modified date on publish is always checked for all page types,
    /// except on News Item Page, Press Release, Search Page, Product Page, Latest News Page & Generic List Page
    /// </summary>
    public class SitePagePropertiesTransform : ContentDataModelBasePropertiesTransform
    {
        public SitePagePropertiesTransform(IBackingTypeResolver backingTypeResolver, IMetaDataResolver metaDataResolver, UIOptions uiOptions) : 
            base(backingTypeResolver, metaDataResolver, uiOptions)
        {
        }

        public override void TransformInstance(IContent source, ContentDataStoreModel target, IModelTransformContext context)
        {
            // set default state checked for update_modified_date checkbox for
            // some specific page type
            if (source is PublicContentPage && !(source is NewsItemPage) && !(source is PressReleasePage)
                && !(source is DefaultSearchPage) && !(source is ProductPage) && !(source is LatestNewsPage) && !(source is GenericListPage))
            {
                target.Properties["ichangetrackable_setchangedonpublish"] = true;
            }
        }
    }
}