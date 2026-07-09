using System;
using System.Collections.Generic;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Ericsson.Core.Models.Pages.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using EPiServer.Find.Helpers.Text;
using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Properties.ContentAreaTheme;
using Ericsson.Core.Models.Properties.ContentAreaWidth;
using TimeZoneNames;
using static Ericsson.Core.Global;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Pages
{
    [ContentType(GUID = "ab79dc38-41a0-47fe-b48f-ddc52638980c",
        GroupName = TypeGroupNames.MWC)]
    [SiteImageUrl(StaticGraphicsFolderPath + "old-article-icon.png")]
    public class SessionPage : MwcBasePage, IShareLinksPage
    {
        public const string SessionPageStartDateFormat = "dddd, MMMM d, yyyy 'at' HH:mm";

        [AllowedTypes(typeof(SpeakerPage))]
        [Display(Order = 800, GroupName = TabGroupNames.Tags)]
        public virtual IList<ContentReference> Speakers { get; set; }
        
        [CultureSpecific]
        [Display(Order = 100, GroupName = TabGroupNames.Content)]
        [Required]
        public virtual string EventTitle { get; set; }

        [CultureSpecific]
        [Display(Order = 150, GroupName = TabGroupNames.Content)]
        [Required]
        public virtual XhtmlString EventHeading { get; set; }

        [CultureSpecific]
        [Display(Order = 170, GroupName = TabGroupNames.Content)]
        [UIHint(UIHint.Textarea)]
        public override string Preamble { get; set; }
        
        [CultureSpecific]
        [Display(Order = 180, GroupName = TabGroupNames.Content)]
        public virtual string EventLocation { get; set; }
        
        [CultureSpecific]
        [Display(Order = 190, GroupName = TabGroupNames.Content)]
        public virtual string EventHostedBy { get; set; }

        [Display(Order = 200, GroupName = TabGroupNames.Content)]
        [UIHint("DateTimePicker")]
        [Required]
        public virtual string StartDateTimeString { get; set; }

        [Display(Order = 300, GroupName = TabGroupNames.Content)]
        [UIHint("DateTimePicker")]
        [Required]
        public virtual string EndDateTimeString { get; set; }

        [SelectOne(SelectionFactoryType = typeof(TimezoneSelectionFactory))]
        [Display(Order = 400, GroupName = TabGroupNames.Content)]
        public virtual string TimeZone { get; set; }
        
        [CultureSpecific]
        [Display(Order = 550, GroupName = TabGroupNames.Content)]
        public override ContentArea SubMenuArea { get; set; }

        [CultureSpecific]
        [Display(Name = "Main body", Order = 700, GroupName = TabGroupNames.Content)]
        public override XhtmlString MainBody { get; set; }
        

        
        #region Content area 1

        [CultureSpecific]
        [Display(Order = 950, GroupName = TabGroupNames.Content)]
        [ScaffoldColumn(false)]
        public virtual string ContentArea1Heading { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 960)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea1BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 970)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea1Width { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(Order = 980, GroupName = TabGroupNames.Content)]
        public virtual bool ContentArea1UseStaggered { get; set; }

        [CultureSpecific]
        [Display(Order = 990, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea1 { get; set; }

        #endregion


        #region Content area 2

        [CultureSpecific]
        [Display(Order = 1000, GroupName = TabGroupNames.Content)]
        [ScaffoldColumn(false)]
        public virtual string ContentArea2Heading { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1010)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea2BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1020)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea2Width { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(Order = 1030, GroupName = TabGroupNames.Content)]
        public virtual bool ContentArea2UseStaggered { get; set; }

        [CultureSpecific]
        [Display(Order = 1040, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea2 { get; set; }

        #endregion
        
        #region Content area 3

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1050)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaThemeSelectionFactory))]
        public virtual string ContentArea3BackgroundColor { get; set; }

        [Searchable(false)]
        [CultureSpecific]
        [Display(GroupName = TabGroupNames.Content, Order = 1060)]
        [SelectOne(SelectionFactoryType = typeof(ContentAreaWidthSelectionFactory))]
        public virtual string ContentArea3Width { get; set; }
        
        [Searchable(false)]
        [CultureSpecific]
        [Display(Order = 1070, GroupName = TabGroupNames.Content)]
        public virtual bool ContentArea3UseStaggered { get; set; }

        [CultureSpecific]
        [Display(Order = 1080, GroupName = TabGroupNames.Content)]
        public virtual ContentArea ContentArea3 { get; set; }

        #endregion


        [ScaffoldColumn(false)] 
        public override string Heading
        {
            get => EventHeading?.ToHtmlString()?.StripHtml() ?? string.Empty;
            set {}
        }

        [ScaffoldColumn(false)] public DateTime StartDateTime => ParseDateTime(StartDateTimeString);

        [ScaffoldColumn(false)] public DateTime EndDateTime => ParseDateTime(EndDateTimeString);

        private DateTime ParseDateTime(string dateTimeString)
        {
            if (string.IsNullOrEmpty(dateTimeString))
            {
                return DateTime.MinValue;
            }

            return DateTime.TryParse(dateTimeString, CultureInfo.InvariantCulture, DateTimeStyles.None,
                out var endDateTime)
                ? endDateTime
                : DateTime.MinValue;
        }

        public string GetSessionStartTimeString()
        {
            var dateString = StartDateTime.ToString(SessionPageStartDateFormat, Language);
            if (string.IsNullOrWhiteSpace(TimeZone))
            {
                return dateString;
            }
            try
            {
                var timeZone = TZNames.GetAbbreviationsForTimeZone(TimeZone, "en-US").Standard;
                return $"{dateString} ({timeZone})"; 
            }
            catch (Exception e)
            {
                // ignore
            }
            return dateString;
        }

        public string GetHeading()
        {
            return string.IsNullOrWhiteSpace(Heading) ? Name : Heading;
        }
        
    }
}