using Advanced.CMS.ApprovalReviews;
using Advanced.CMS.ExternalReviews;
using EPiServer.Core;
using EPiServer.Framework;
using EPiServer.Framework.Initialization;
using EPiServer.Framework.Localization;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Ericsson.Website.Initialization
{
    [InitializableModule]
    [ModuleDependency(typeof(FrameworkInitialization))]
    public class ExternalReviewInitialization : IConfigurableModule
    {
        public void Initialize(InitializationEngine context)
        {
        }

        public void Uninitialize(InitializationEngine context)
        {
        }

        public void ConfigureContainer(ServiceConfigurationContext context)
        {
            context.Services.Configure<ExternalReviewOptions>(options =>
            {
                options.EditableLinksEnabled = true;
                options.EmailEdit = LocalizationService.Current.GetString("/advancedreviews/emailedittemplate");
                options.EmailView = LocalizationService.Current.GetString("/advancedreviews/emailviewtemplate");
            });

            context.Services.AddTransient<ISiteUriResolver, ExternalReviewSiteUriResolver>();
        }
    }

    [ServiceConfiguration(ServiceType = typeof(ISiteUriResolver))]
    public class ExternalReviewSiteUriResolver : ISiteUriResolver
    {
        public Uri GetUri(ContentReference contentReference)
        {
            var editHost = SiteDefinition.Current.Hosts.FirstOrDefault(i => i.Type == HostDefinitionType.Edit);

            return editHost == null ? SiteDefinition.Current.SiteUrl : editHost.Url;
        }
    }
}