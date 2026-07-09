using System;
using EPiServer;
using EPiServer.Cms.Shell.Service.Internal;
using EPiServer.Cms.Shell.UI.Rest.Approvals.Internal;
using EPiServer.Cms.Shell.UI.Rest.Projects.Internal;
using EPiServer.Core;
using EPiServer.Data.Entity;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Services.Implementations;

/// <summary>
/// This class will override the default createDraft method
/// to add our custom logic for update_modified_date checkbox 
/// </summary>
public class CustomContentService: ContentService
{
    private readonly ProjectLoaderService _projectLoaderService;

    private readonly IContentVersionRepository _contentVersionRepository;
    
    public CustomContentService(
        IContentRepository contentRepository,
        IContentVersionRepository contentVersionRepository,
        ILanguageBranchRepository languageBranchRepository,
        IContentProviderManager contentProviderManager,
        AncestorReferencesLoader ancestorReferencesLoader,
        LanguageSelectorFactory languageSelectorFactory,
        ISiteDefinitionRepository siteDefinitionRepository,
        ProjectLoaderService projectLoaderService,
        ContentEvents contentEvents,
        UIOptions uiOptions,
        IStatusTransitionEvaluator statusTransitionEvaluator,
        ApprovalService approvalService,
        SaveActionRuleEngine ruleEngine)
        : base(contentRepository, contentVersionRepository, languageBranchRepository, contentProviderManager, ancestorReferencesLoader, languageSelectorFactory, siteDefinitionRepository, projectLoaderService, contentEvents, uiOptions, statusTransitionEvaluator, approvalService, ruleEngine)
    {
        _projectLoaderService = projectLoaderService;
        _contentVersionRepository = contentVersionRepository;
    }
    
    /// <summary>
    /// Override this method to add our custom logic for update modified date
    /// checkbox for some specific page type
    /// </summary>
    /// <param name="contentLink"></param>
    /// <param name="setAsCommonDraft"></param>
    /// <returns></returns>
    public override ContentVersion CreateDraft(ContentReference contentLink, bool setAsCommonDraft)
    {
        var content = Get<IContent>(contentLink, ServiceLocator.Current.GetInstance<IContentLanguageAccessor>().Language);
        var readOnly = content as IReadOnly;
        if (readOnly != null && readOnly.IsReadOnly)
        {
            content = (IContent)readOnly.CreateWritableClone();
        }
        
        // add our custom logic to update modified date for some specific page types
        var changeTrackable = content as IChangeTrackable;
        if (changeTrackable != null && content is PublicContentPage && !(content is NewsItemPage) && !(content is PressReleasePage)
            && !(content is DefaultSearchPage) && !(content is ProductPage) && !(content is LatestNewsPage) && !(content is GenericListPage))
        {
            changeTrackable.SetChangedOnPublish = true;
        }
        
        var versionable = content as IVersionable;
        if (versionable != null && versionable.StartPublish != null && versionable.StartPublish > DateTime.Now)
        {
            IVersionable versionable2 = Get<IContent>(contentLink.ToReferenceWithoutVersion()) as IVersionable;
            if (versionable2 != null && versionable2.Status == VersionStatus.Published)
            {
                versionable.StartPublish = versionable2.StartPublish;
            }
        }
        
        var saveAction = (SaveAction)641;
        if (_projectLoaderService.IsInProjectMode)
        {
            saveAction |= SaveAction.SkipSetCommonDraft;
        }
        
        var contentReference = Save(content, saveAction, AccessLevel.Edit);
        if (setAsCommonDraft)
        {
            _contentVersionRepository.SetCommonDraft(contentReference);
        }
        return _contentVersionRepository.Load(contentReference);
    }
}