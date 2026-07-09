using EPiBootstrapArea.Models.Styles;
using EPiServer;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Business.Attributes;
using Ericsson.Core.Factories.Styles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using EPiBootstrapArea.Models;
using Ericsson.Core.Models.Interfaces;

namespace Ericsson.Core.Models.Blocks
{
    /// <summary>
    /// Base class for all block types on the site
    /// </summary>
    [EricssonAvailableContent(Excludes = new[] { typeof(GenericSearchBlock) })]
    [ShowStylePropertyForRoles(Global.CmsRole.StoryTellingEditor, Global.CmsRole.Administrators, Global.CmsRole.CmsAdmins, Global.CmsRole.WebAdmins)]
    public abstract class SiteBlockData : BlockData, IStyleConfig, IRenderInContentArea, IEriChangeTrackable
    {
        private string _blockId;

        [Ignore]
        public string BlockId
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_blockId))
                {
                    var contentProperty = this.GetType().GetProperty("ContentLink");
                    if (contentProperty != null)
                    {
                        var contentReference =
                            GetType().GetProperty("ContentLink")?.GetValue(this, null) as ContentReference;
                        _blockId = contentReference?.ID.ToString() ?? "-1";
                    }
                    else
                    {
                        _blockId = "-1";
                    }

                }

                return _blockId;
            }
        }

        private string _typeName;

        [Ignore]
        public string TypeName
        {
            get
            {
                var result = _typeName;
                if (string.IsNullOrEmpty(result))
                {
                    _typeName = this.GetOriginalType().Name;
                    result = _typeName;
                }

                return result;
            }
            set { _typeName = value; }
        }

        // Holds old value to map to DisplayOption in migrating
        [JsonIgnore]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [Display(Name = "Block width", Description = "Sets the width of the block in cloumns.",
            GroupName = Global.TabGroupNames.ImportData, Order = 20)]
        [NotShowInTranslationView]
        public virtual string Width { get; set; }

        #region Style Configuration Area

        #region hidden

        [ScaffoldColumn(false)]
        [Searchable(false)]
        public virtual int? StyleHeight { get; set; }

        [ScaffoldColumn(false)]
        [Searchable(false)]
        public virtual int? StyleWidth { get; set; }

        public bool IsAbsolute => StyleTop.HasValue || StyleLeft.HasValue || StyleRight.HasValue;

        [ScaffoldColumn(false)]
        [Searchable(false)]
        public virtual int? StyleTop { get; set; }

        [ScaffoldColumn(false)]
        [Searchable(false)]
        public virtual int? StyleLeft { get; set; }

        [ScaffoldColumn(false)]
        [Searchable(false)]
        public virtual int? StyleRight { get; set; }

        #endregion

        [GroupingHeader("Animation effects")]
        [SelectOne(SelectionFactoryType = typeof(AnimationSelectionFactory))]
        [Display(Order = 60, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string StyleAnimation { get; set; }

        [Range(0, 100)]
        [Display(Order = 70, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual int? StyleSpeed { get; set; }

        [SelectOne(SelectionFactoryType = typeof(OrientationSelectionFactory))]
        [Display(Order = 78, GroupName = Global.TabGroupNames.StyleSetting)]
        [Searchable(false)]
        [ScaffoldColumn(false)]
        [NotShowInTranslationView]
        public virtual string StyleOrientation { get; set; }

        public Dictionary<string, string> GetAttributesData()
        {
            var attributes = new Dictionary<string, string>();
            if (StyleSpeed > 0)
            {
                attributes.Add("data-speed", $"{StyleSpeed}");
            }

            if (!string.IsNullOrWhiteSpace(StyleOrientation))
            {
                attributes.Add("data-orientation", StyleOrientation);
            }
            return attributes;
        }

        #endregion

        public string GetPositionStyles()
        {
            if (!IsAbsolute)
            {
                return string.Empty;
            }

            var style = new StringBuilder();

            if (StyleTop.HasValue)
            {
                IStyleConfig.AppendStyle(style, "--top", $"{StyleTop}vh");
            }

            if (StyleLeft.HasValue)
            {
                IStyleConfig.AppendStyle(style, "left", $"{StyleLeft}vw");
                IStyleConfig.AppendStyle(style, "max-width", $"calc(100vw - {StyleLeft}vw - 24px)");
            }
            else if (StyleRight.HasValue)
            {
                IStyleConfig.AppendStyle(style, "right", $"{StyleRight}vw");
                IStyleConfig.AppendStyle(style, "max-width", $"calc(100vw - {StyleRight}vw - 24px)");
            }

            return style.ToString();
        }

        public string GetStyleInline()
        {
            try
            {
                var style = new StringBuilder();

                if (StyleWidth.HasValue)
                {
                    IStyleConfig.AppendStyle(style, "width", $"{StyleWidth}px");
                }

                style.Append(GetPositionStyles());
                return style.ToString();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return string.Empty;
            }
        }

        public virtual string GetClassStyle()
        {
            var classes = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(StyleAnimation))
            {
                classes.Append($" {StyleAnimation}");
            }
            if (IsAbsolute)
            {
                classes.Append($" has-inset");
            }

            return classes.ToString();
        }

        [Ignore]
        public virtual bool ShouldRender => true;   

        #region Eri ChangeTrackable

        [ScaffoldColumn(false)]
        public virtual DateTime ActualSavedTime { get; set; }

        #endregion

    }
}
