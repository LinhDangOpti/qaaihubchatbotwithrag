using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.PlugIn;
using EPiServer.Scheduler;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Ericsson.Core.Factories;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Blocks.Quote;
using Ericsson.Core.Services.Interfaces.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace Ericsson.Core.Schedulers.UpdateBlankValue
{
    [ScheduledPlugIn(DisplayName = "Update blocks blank option",
        Description = "Update blank option to default option in: Teaser editorial block, Container block, Counter Ticker Block,Highlighted text block, Text with Media block, Quote block")]
    public class UpdateBlankValueJob : ScheduledJobBase
    {
        private readonly IContentRepository _contentRepository;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly IWebsiteLogger _logger;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentModelUsage _iContentModelUsage;
        public UpdateBlankValueJob()
        {
            IsStoppable = true;
            _contentRepository = ServiceLocator.Current.GetInstance<IContentRepository>();
            _cancellationTokenSource = new CancellationTokenSource();
            _logger = ServiceLocator.Current.GetInstance<IWebsiteLogger>();
            _contentTypeRepository = ServiceLocator.Current.GetInstance<IContentTypeRepository>();
            _iContentModelUsage = ServiceLocator.Current.GetInstance<IContentModelUsage>();
        }

        public override void Stop()
        {
            OnStatusChanged("The job execution was canceled");
            _cancellationTokenSource.Cancel();
            base.Stop();
        }
        public override string Execute()
        {
            try
            {
                //Call OnStatusChanged to periodically notify progress of job for manually started jobs

                OnStatusChanged("Starting Update blocks blank option");
                var resultsExcute = UpdateBlocksBlankOption();
                OnStatusChanged("Update blocks blank option finished.");

                return $"Job execution completed </br> {resultsExcute}";
            }
            catch (Exception ex)
            {
                OnStatusChanged($"An error occurred: {ex.Message}.");
                _logger.Error(ex, "Update blocks blank option");
                throw;
            }
        }

        private string UpdateBlocksBlankOption()
        {
            var results = "";

            //1 ContainerBlock
            var containerBlocks = GetContainerBlocks();

            results += $"Container block ({containerBlocks.Count}): ";
            foreach (var block in containerBlocks)
            {
                var writable = block.CreateWritableClone() as ContainerBlock;

                writable.Layout = ContainerBlockLayoutValue.Two_One;

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }
            results += "<br>";

            //2 CounterBlock
            var counterBlock = GetCounterBlocks();

            results += $"Counter/Ticker block ({counterBlock.Count}): ";
            foreach (var block in counterBlock)
            {
                var writable = block.CreateWritableClone() as CounterBlock;

                writable.Theme ??= Global.Theme.DarkGray;

                writable.HeadingSize ??= Global.HeadingSize.H1;

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }
            results += "<br>";


            //3 HighlightedTextBlock
            var highlightedTextBlock = GetHighlightedTextBlocks();

            results += $"Highlighted text block ({highlightedTextBlock.Count}): ";
            foreach (var block in highlightedTextBlock)
            {
                var writable = block.CreateWritableClone() as HighlightedTextBlock;

                writable.Theme ??= Global.Theme.Blue;

                writable.HeadingSize ??= Global.HeadingSize.H3;

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }
            results += "<br>";

            //4 TeaserEditorialWithVideoBlock
            var teaserEditorialWithVideoBlock = GetTeaserEditorialWithVideoBlocks();

            results += $"Teaser editorial block ({teaserEditorialWithVideoBlock.Count}): ";
            foreach (var block in teaserEditorialWithVideoBlock)
            {
                var writable = block.CreateWritableClone() as TeaserEditorialWithVideoBlock;

                writable.MediaPlacement ??= "top";

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }
            results += "<br>";

            //5 TextWithKalturaVideoBlock
            var textWithKalturaVideoBlock = GetTextWithKalturaVideoBlocks();

            results += $"Text with media block ({textWithKalturaVideoBlock.Count}): ";
            foreach (var block in textWithKalturaVideoBlock)
            {
                var writable = block.CreateWritableClone() as TextWithKalturaVideoBlock;

                writable.VideoPlacement ??= "top";

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }
            
            //6 QuoteBlock
            var quoteBlocks = GetQuoteBlocks();

            results += $"Quote block ({quoteBlocks.Count}): ";
            foreach (var block in quoteBlocks)
            {
                var writable = block.CreateWritableClone() as QuoteBlock;

                writable.MediaPosition ??= "media-right";

                writable.BackgroundColor ??= "bg-blue";

                var writeableiContent = (IContent)writable;

                _contentRepository.Save(writeableiContent, SaveAction.Patch, AccessLevel.NoAccess);

                results += writeableiContent.ContentLink.ID + ", ";
            }

            return results;
        }

        private List<ContainerBlock> GetContainerBlocks()
        {
            // get all usages of ContainerBlock, including versions
            var contentType = _contentTypeRepository.Load<ContainerBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as ContainerBlock).Where(block => block is { Layout: null }).ToList();
        }

        private List<CounterBlock> GetCounterBlocks()
        {
            // get all usages of CounterBlock, including versions
            var contentType = _contentTypeRepository.Load<CounterBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as CounterBlock).Where(block => block is { Theme: null } or { HeadingSize: null }).ToList();
        }

        private List<HighlightedTextBlock> GetHighlightedTextBlocks()
        {
            // get all usages of HighlightedTextBlock, including versions
            var contentType = _contentTypeRepository.Load<HighlightedTextBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as HighlightedTextBlock).Where(block => block is { Theme: null } or { HeadingSize: null }).ToList();
        }

        private List<QuoteBlock> GetQuoteBlocks()
        {
            // get all usages of QuoteBlock, including versions
            var contentType = _contentTypeRepository.Load<QuoteBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as QuoteBlock).Where(block => block is { BackgroundColor: null } or { MediaPosition: null }).ToList();
        }

        private List<TeaserEditorialWithVideoBlock> GetTeaserEditorialWithVideoBlocks()
        {
            // get all usages of TeaserEditorialWithVideoBlock, including versions
            var contentType = _contentTypeRepository.Load<TeaserEditorialWithVideoBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as TeaserEditorialWithVideoBlock).Where(block => block is { MediaPlacement: null }).ToList();
        }

        private List<TextWithKalturaVideoBlock> GetTextWithKalturaVideoBlocks()
        {
            // get all usages of TextWithKalturaVideoBlock, including versions
            var contentType = _contentTypeRepository.Load<TextWithKalturaVideoBlock>();
            var contentUsages = _iContentModelUsage.ListContentOfContentType(contentType);

            // get distinct content references with version
            var contentReferences = contentUsages
                .Select(x => x.ContentLink)
                .Distinct()
                .ToList();

            // fetch data from DB
            var instances = contentReferences
                .Select(contentReference => _contentRepository.Get<IContent>(contentReference))
                .ToList();

            return instances.Select(content => content as TextWithKalturaVideoBlock).Where(block => block is { VideoPlacement: null }).ToList();
        }
    }
}