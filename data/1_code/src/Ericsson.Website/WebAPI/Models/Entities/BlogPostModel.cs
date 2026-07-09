namespace Ericsson.Website.WebApi.Models.Entities
{
    /// <summary>
    /// Web API model for Blog post page
    /// </summary>
    /// <seealso cref="Ericsson.Website.WebApi.Models.Entities.ListablePageModel" />
    public class BlogPostModel : ListablePageModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BlogPostModel"/> class.
        /// </summary>
        public BlogPostModel()
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BlogPostModel"/> class base on an existing public content model.
        /// </summary>
        /// <param name="publicContentModel">The public content model.</param>
        public BlogPostModel(PublicContentModel publicContentModel) : base(publicContentModel)
        {

        }
    }
}