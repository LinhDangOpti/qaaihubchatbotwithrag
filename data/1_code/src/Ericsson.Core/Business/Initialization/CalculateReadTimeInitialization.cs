using EPiServer;
using EPiServer.Core;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business.Initialization
{
    /// <summary>
    /// Update time reading estimation when publishing content
    /// </summary>
    [InitializableModule]
    [ModuleDependency(typeof(EPiServer.Web.InitializationModule))]
    public class CalculateReadTimeInitialization : IInitializableModule
    {
        public void Initialize(InitializationEngine context)
        {
            var contentEvents = ServiceLocator.Current.GetInstance<IContentEvents>();
            contentEvents.SavingContent += OnSavingContent;
        }

        public void Uninitialize(InitializationEngine context)
        {
            var contentEvents = ServiceLocator.Current.GetInstance<IContentEvents>();
            contentEvents.PublishingContent -= OnSavingContent;
        }

        private void OnSavingContent(object sender, ContentEventArgs e)
        {
            if (e.Content is IHasAutomatedReadingTime content)
            {
                var page = content as PublicContentPage;
                var calculator = new ReadTimeCalculator();
                var estimate = calculator.CalculateSecondsFromHtmlString(page?.MainBody );

                content.AutomaticReadTimeEstimate = estimate;
            }
        }
    }
}