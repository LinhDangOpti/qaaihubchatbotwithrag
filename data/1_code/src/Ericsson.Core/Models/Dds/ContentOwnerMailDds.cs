#nullable enable
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer;
using EPiServer.Core;
using EPiServer.Data.Dynamic;
using EPiServer.DataAbstraction;
using EPiServer.ServiceLocation;
using Ericsson.Core.Business.Attributes;

namespace Ericsson.Core.Models.Dds
{
    /// <summary>
    /// Content mail owner job settings
    /// </summary>
    [EPiServerDataStore(AutomaticallyRemapStore = true, AutomaticallyCreateStore = true)]
    public class ContentOwnerMailDds : BaseDynamicDataModel
    {
        /// <summary>
        /// Job mode
        /// </summary>
        public JobMode JobMode { get; set; }

        /// <summary>
        /// Add mail owner configuration
        /// </summary>
        public AddMailOwner? AddMailOwnerConfig { get; set; }

        /// <summary>
        /// switch mail owner configuration
        /// </summary>
        public SwitchMailOwner? SwitchMailOwnerConfig { get; set; }

        public static ContentOwnerMailDds Default()
        {
            return new ContentOwnerMailDds
            {
                AddMailOwnerConfig = new AddMailOwner
                {
                    ApplyForLanguageVersion = false,
                    ContentTypeIds = new List<int>(),
                    Disable = false,
                    NewMail = "newmail@ericsson.com",
                    RootId = "1",
                },
                SwitchMailOwnerConfig = new SwitchMailOwner
                {
                    ContentTypeIds = new List<int>(),
                    NewMail = "newmail@ericsson.com",
                    OldMail = "oldmail@ericsson.com",
                    RootId = "1",
                },
                JobMode = JobMode.Add
            };
        }

    }
    /// <summary>
    /// Update Mail owner job mode 
    /// </summary>
    public enum JobMode
    {
        /// <summary>
        /// Switch from one mail to another
        /// </summary>
        Switch,
        /// <summary>
        /// Add mail for content
        /// </summary>
        Add,

    }

    [EPiServerDataStore(AutomaticallyRemapStore = true, AutomaticallyCreateStore = true)]
    public class AddMailOwner : BaseMailOwnerMapping
    {

    }

    [EPiServerDataStore(AutomaticallyRemapStore = true, AutomaticallyCreateStore = true)]
    public class SwitchMailOwner : BaseMailOwnerMapping
    {

        /// <summary>
        /// Switch mail from 
        /// </summary>
        [EriEmailAddress(ErrorMessage = "Email must belong to ericsson group")]
        public string OldMail { get; set; } = string.Empty;
        public override string ToString()
        {
            return $@"{base.ToString()}; 
    - oldMail: {OldMail}";
        }


    }

    /// <summary>
    /// Content 
    /// </summary>
    public class ContentInfo
    {
        public string Name { get; set; } = null!;

        public string Id { get; set; } = null!;
    }
    public class BaseMailOwnerMapping
    {

        /// <summary>
        /// Switch to mail
        /// </summary>
        [EriEmailAddress(ErrorMessage = "Email must belong to ericsson group")]
        [Required(AllowEmptyStrings = false)]
        public string NewMail { get; set; } = string.Empty;


        /// <summary>
        /// root content to run job
        /// </summary>
        [Required(AllowEmptyStrings = false)]
        public string RootId { get; set; } = null!;

        private string? _rootName;
        
        /// <summary>
        /// Root node name
        /// </summary>
        public string RootName
        {
            set { }
            get
            {
                if (_rootName != null)
                {
                    return _rootName;
                }
                var rootRef = new ContentReference(RootId);
                if (ContentReference.IsNullOrEmpty(rootRef))
                {
                    _rootName = "Root";
                }
                var repo = ServiceLocator.Current.GetInstance<IContentRepository>();

                _rootName = repo.TryGet<IContent>(rootRef, out var content) ? content.Name : "Root";
                return _rootName;
            }
        }

        /// <summary>
        /// Available content type that job can use to filter content
        /// </summary>
        public List<int> ContentTypeIds { get; set; } = new List<int>();

        public bool Disable { get; set; }

        /// <summary>
        /// Ignore root node from adding or switching mail
        /// </summary>
        public bool IgnoreRootNode { get; set; } = false;

        /// <summary>
        /// include sub item of root node to run add or switch mail
        /// </summary>
        public bool IncludeSubItems { get; set; } = true;

        /// <summary>
        /// Job will run add or switch mail for all language version of all contents
        /// </summary>
        public bool ApplyForLanguageVersion { get; set; }

        /// <summary>
        /// Job will run add or switch mail for master language version of all contents
        /// </summary>
        public bool ApplyForMasterVersion { get; set; }

        public override string ToString()
        {
            var contentTypeList = ContentTypeIds.Any() ? ServiceLocator.Current.GetInstance<IContentTypeRepository>().List()
                .Where(m => ContentTypeIds.Contains(m.ID)) : new List<ContentType>();

            return @$"Config Information: 
    - root: {RootId}, root name: {RootName}; 
    - page templates: {string.Join(", ", contentTypeList.Select(t => t.LocalizedName))}; 
    - applied language: master {ApplyForMasterVersion}, langVersion {ApplyForLanguageVersion}
    - newMail: {NewMail};";
        }


    }
}