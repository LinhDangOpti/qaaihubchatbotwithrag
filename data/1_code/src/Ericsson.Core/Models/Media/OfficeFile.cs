using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Framework.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Interfaces;
using System.ComponentModel.DataAnnotations;
using static Ericsson.Core.Global;

namespace Ericsson.Core.Models.Media
{
    [ContentType(
        GUID = "fef1a6fc-bb94-41ce-8967-5f6403bf2000", DisplayName = "Office document file",
        Description = "Office document media type as doc, docx, rtf, odt, ott, txt, xls, xlsx, ods, ots, ppt, pptx, pps, odp, otp, odg",
        GroupName = TypeGroupNames.Default)]
    [MediaDescriptor(ExtensionString = "doc,docx,rtf,odt,ott,txt,xls,xlsx,ods,ots,ppt,pptx,pps,odp,otp,odg")]
    public class OfficeFile : GenericMedia, IMediaSearchEngineSetting
    {
        [ScaffoldColumn(false)]
        public override bool IndexingDisabled { get; set; }

        [Searchable(false)]
        [Display(GroupName = TabGroupNames.Settings, Order = 100)]
        [CultureSpecific]
        [SelectOne(SelectionFactoryType = typeof(FileSearchEngineVisibilitySelectionFactory))]
        public virtual string SearchEngineVisibility
        {
            get
            {
                string propValue = this.GetPropertyValue(image => image.SearchEngineVisibility);
                if (!string.IsNullOrEmpty(propValue))
                {
                    return propValue;
                }

                return this.GetPropertyValue(image => image.IndexingDisabled) ? RobotConfiguration.NoindexNofollow : RobotConfiguration.IndexFollow;
            }

            set => this.SetPropertyValue(image => image.SearchEngineVisibility, value);
        }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            SearchEngineVisibility = RobotConfiguration.NoindexNofollow;
        }
    }
}