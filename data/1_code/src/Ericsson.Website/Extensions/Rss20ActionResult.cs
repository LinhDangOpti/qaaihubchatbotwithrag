using Ericsson.Core;
using System.Xml;
using Ericsson.Core.Models.PodcastRss;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Extensions
{
    public class Rss20ActionResult : ActionResult
    {
        private readonly ItunesSyndicationFeed _rss20FeedFormatterExtend;
        public Rss20ActionResult(ItunesSyndicationFeed syndicationFeed)
        {
            _rss20FeedFormatterExtend = syndicationFeed;
        }

        public override void ExecuteResult(ActionContext context)
        {
            context.HttpContext.Response.ContentType = "application/rss+xml";
            var feedFormatter = new Rss20FeedFormatterExtend(_rss20FeedFormatterExtend);

            using (XmlWriter baseWriter = XmlWriter.Create(context.HttpContext.Response.Body,
                new XmlWriterSettings { ConformanceLevel = ConformanceLevel.Document, Indent = true }))

                feedFormatter.WriteTo(baseWriter);
        }
    }
}