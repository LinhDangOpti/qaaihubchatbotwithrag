namespace Ericsson.Website.WebApi.Models.Entities
{
    /// <summary>
    /// Web API model for Listable Page
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Models.Entities.PublicContentModel" />
    public class ListablePageModel : PublicContentModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListablePageModel"/> class.
        /// </summary>
        public ListablePageModel()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListablePageModel"/> class base on an existing public content model.
        /// </summary>
        /// <param name="publicContentModel">The public content model.</param>
        public ListablePageModel(PublicContentModel publicContentModel) : base(publicContentModel)
        {

        }
    }
}