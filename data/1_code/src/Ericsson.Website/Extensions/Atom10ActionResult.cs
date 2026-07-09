using System.ServiceModel.Syndication;
using System.Xml;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Extensions
{
    public sealed class Atom10ActionResult : ActionResult
    {
        private readonly SyndicationFeed syndicationFeed;

        /// <summary>
        /// Initializes a new instance of the <see cref="Atom10ActionResult"/> class.
        /// </summary>
        /// <param name="syndicationFeed">The Rss 2.0 <see cref="SyndicationFeed" />.</param>
        public Atom10ActionResult(SyndicationFeed syndicationFeed)
        {
            this.syndicationFeed = syndicationFeed;
        }

        /// <summary>
        /// Executes the call to the ActionResult method and returns the created feed to the output response.
        /// </summary>
        /// <param name="context">The context in which the result is executed. The context information includes the 
        /// controller, HTTP content, request context, and route data.</param>
        public override void ExecuteResult(ActionContext context)
        {
            context.HttpContext.Response.ContentType = "application/atom+xml";
            Atom10FeedFormatter feedFormatter = new Atom10FeedFormatter(this.syndicationFeed);

            using (XmlWriter baseWriter = XmlWriter.Create(context.HttpContext.Response.Body,
                new XmlWriterSettings { ConformanceLevel = ConformanceLevel.Document, Indent = true }))

                feedFormatter.WriteTo(baseWriter);
        }
    }
}