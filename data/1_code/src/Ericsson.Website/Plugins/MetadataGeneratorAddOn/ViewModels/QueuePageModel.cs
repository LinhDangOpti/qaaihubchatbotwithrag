using System.Collections.Generic;
namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.ViewModels
{
    public abstract class BasePageModel
    {
        public IEnumerable<PageDetailModel> Pages { get; set; }

        public abstract PageType PageType { get; }

        public abstract string Title { get; }

        public abstract string NoItemMessage { get; }
    }
    public class QueuePageModel : BasePageModel
    {
        public override PageType PageType => PageType.Queued;

        public override string Title => "Pages haven't re-generate after child block changed";

        public override string NoItemMessage => "No item in Queued";
    }

    public class RelatedPageModel : BasePageModel
    {
        public override PageType PageType => PageType.Related;

        public override string Title => "Related Pages of this Block";

        public override string NoItemMessage => "Block is not used anywhere";

    }

    public enum PageType
    {
        None,
        Related,
        Queued
    }
}
