using EPiServer;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.Filters;
using EPiServer.Find.Cms;
using EPiServer.Framework.Localization;
using EPiServer.Globalization;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using EPiServer.Web;
using EPiServer.Web.Routing;
using Ericsson.Configuration;
using Ericsson.Core.Business.Extensions;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Interfaces;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Models.Pages.Abstractions;
using Ericsson.Core.Models.ViewModels.Layouts;
using Ericsson.Core.Models.ViewModels.Links;
using Ericsson.Core.Services.Interfaces.Caching;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Globalization;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;

namespace Ericsson.Core.Helpers;

/// <summary>
/// Static class to provide helpers function regarding left side menu, mega menu.
/// </summary>
public static class MenuHelpers
{
    private static IContentRepository ContentRepo => ServiceLocator.Current.GetInstance<IContentRepository>();
    private static IUrlResolver UrlResolver => ServiceLocator.Current.GetInstance<IUrlResolver>();
    private static ILanguageBranchRepository LangBranchRepo => ServiceLocator.Current.GetInstance<ILanguageBranchRepository>();
    private static ISettingRepository SettingRepo => ServiceLocator.Current.GetInstance<ISettingRepository>();
    private static IWebsiteCache WebsiteCache => ServiceLocator.Current.GetInstance<ICachingProviderFactory>().Create();
    private static IGlobalizationService _globalizationService => ServiceLocator.Current.GetInstance<IGlobalizationService>();
    private static IHttpContextAccessor _httpContextAccessor => ServiceLocator.Current.GetInstance<IHttpContextAccessor>();
    private static EbusinessConfiguration EbusinessConfiguration => ServiceLocator.Current.GetInstance<EbusinessConfiguration>();

    public static string MegaMenuItemCacheKeyFormat = "MegaMenuItemCache_menuItemPage:{0}_Language:{1}";
    public static string MegaMenuLinkColumnCacheKeyFormat = "MegaMenuItem_LinkColumnCache_MenuItemPage:{0}_Language:{1}";
    public static string MegaMenuTabularMenuItemCacheKeyFormat = "MegaMenu_TabularMenuItemsCache_ThirdLevelItems_SecondMenuItemPage:{0}_Language:{1}";
    
    /// <summary>
    /// Gets the mega menu base on current site settings.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <returns></returns>
    public static TopNavigationModel GetMegaMenu(PublicContentPage currentPage)
    {
        var model = new TopNavigationModel
        {
            ApplicationToggleItems = GetApplicationToggleItems(),
            CurrentPageReference = currentPage.ContentLink
        };
        var allItems = new List<MenuItemModel>();

        var settingPage = SettingRepo.SiteSettings;
        // Locate the mega menu container
        if (settingPage != null && !ContentReference.IsNullOrEmpty(settingPage.MegaMenuContainer))
        {
            // Get first level menu items
            var firstLevelPages = new PageDataCollection(ContentRepo.GetChildren<MenuItemPage>(
                settingPage.MegaMenuContainer, new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())));

            // Get the menu container page's sort subpages property
            // Sort the child pages by that sort setting.
            var containerPage = ContentRepo.Get<PageData>(settingPage.MegaMenuContainer,
                new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()));
            if (containerPage != null)
            {
                var sortSubPagesSetting = containerPage.ChildSortOrder;
                new FilterSort(sortSubPagesSetting).Filter(firstLevelPages);
            }

            // Populate the mega menu items
            foreach (var firstLevelPage in firstLevelPages)
            {
                if(firstLevelPage is not MenuItemPage firstLevelMenuItemPage)
                    continue;
                
                var firstLevelMenuItem = CreateMegaMenuItemModel(currentPage, firstLevelMenuItemPage);
                
                //populate featured items into itself and sub items
                firstLevelMenuItem.FeaturedItems = firstLevelMenuItemPage.FeaturedItems is { FilteredItems: not null }
                    ? firstLevelMenuItemPage.FeaturedItems.FilteredItems.Select(i => i.ContentLink).ToList()
                    : [];

                if (firstLevelMenuItem.IsTabularDesign && firstLevelMenuItem.SubItems is { Count: > 0 })
                {
                    var secondLevelPages = ContentRepo.GetChildren<MenuItemPage>(firstLevelMenuItemPage.ContentLink,
                        new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())).ToList();

                    foreach (var subItem in firstLevelMenuItem.SubItems)
                    {
                        var page = secondLevelPages.FirstOrDefault(i =>
                            (!string.IsNullOrEmpty(i.Heading) && i.Heading.Equals(subItem.Title)) ||
                            i.Name.Equals(subItem.Title, StringComparison.OrdinalIgnoreCase));
                        
                        if(page == null)
                            continue;

                        subItem.FeaturedItems = page.FeaturedItems is { FilteredItems: not null }
                            ? page.FeaturedItems.FilteredItems.Select(i => i.ContentLink).ToList()
                            : [];
                    }
                }
                
                ExpandMegaMenuItem(firstLevelMenuItem);
                
                allItems.Add(firstLevelMenuItem);
            }
        }

        model.AllItems = allItems;

        // Globalization
        if (!ContentReference.IsNullOrEmpty(settingPage?.CurrentMarketTag))
        {
            // If the current site is configured for a specified market tag, load that market tag
            if (ContentRepo.TryGet<MarketTagPage>(settingPage.CurrentMarketTag, out var currentMarketTagPage))
            {
                model.CurrentMarketId = currentMarketTagPage.ContentLink.ID;
                model.CurrentMarketName = currentMarketTagPage.MarketName;
                model.CurrentMarketShortCode = _globalizationService.GetUserMarketShortCode(currentMarketTagPage);
            }
        }
        else
        {
            // If the current site is global site, load market information from cookie.
            if (_httpContextAccessor.HttpContext != null)
            {
                model.CurrentMarketId = _globalizationService.GetUserMarketId(_httpContextAccessor.HttpContext);
                model.CurrentMarketName = _globalizationService.GetUserMarketName(_httpContextAccessor.HttpContext);
                model.CurrentMarketShortCode = _globalizationService.GetUserMarketShortCode(_httpContextAccessor.HttpContext);
            }
        }

        // Add search page reference
        if (settingPage != null && !ContentReference.IsNullOrEmpty(settingPage.SearchPage))
        {
            model.SearchPageReference = settingPage.SearchPage;
        }

        // Add dashboard page reference
        if (settingPage != null && !ContentReference.IsNullOrEmpty(settingPage.DashboardPage))
        {
            model.DashboardPageReference = settingPage.DashboardPage;
        }

        // Login link to eBusiness portal
        model.EBusinessLoginUrl = EbusinessConfiguration.LoginUrl?.ToLowerInvariant();

        // Link to location page
        model.LocationPageReference = _globalizationService.GetMarketLocationPageReference(model.CurrentMarketId);

        model.MarketSelectorText = LocalizationService.Current.GetString("/topnavigation/globalizationdialog/changelocationtext");

        if (settingPage != null)
        {
            model.EBusinessAccountReportUrl = settingPage.AccountReportLink != null ? UrlResolver.GetUrl(new UrlBuilder(settingPage.AccountReportLink), ContextMode.Default) : null;
            model.EBusinessAccountReportLinkText = settingPage.AccountReportLinkText;
            model.EBusinessAccountReportUrlTarget = settingPage.IsOpenAccountReportLinkInNewTab ? "_blank" : "_self";

            model.ProfileMenuLinks = settingPage.ProfileMenuLinks.ToMenuItemList();
        }

        return model;
    }

    /// <summary>
    /// Gets the left menu model for a specified page with item begin at 2nd level children of root reference.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <param name="rootReference">The root reference.</param>
    /// <returns></returns>
    public static LeftMenuModel GetLeftMenuModel(PublicContentPage currentPage, ContentReference rootReference)
    {
        var model = new LeftMenuModel();

        var allItems = new List<MenuItemModel>();

        // Identify the node which the side menu will begin (one node behind the root reference).
        var pageAncestors = currentPage.Ancestors().ToList();
        var rootReferenceIndex = pageAncestors.IndexOf(rootReference.ID.ToString());

        if (rootReferenceIndex != -1)
        {
            var menuPath = pageAncestors
                .Take(rootReferenceIndex)
                .ToList();

            // If menu path does not contain any page, that mean current page is the direct descendent of root reference,
            // Then, menu path should begin from current page.
            int menuBeginNode;

            if (currentPage.ShowLeftMenuOnlyOneParentPage || !menuPath.Any())
            {
                menuBeginNode = currentPage.ContentLink.ID;
            }
            else
            {
                menuBeginNode = int.Parse(menuPath.Last());

                foreach (var id in menuPath)
                {
                    var menuBeginNodeCheck = int.Parse(id);
                    var contentRefMenuLast = new ContentReference(menuBeginNodeCheck);

                    if (!ContentRepo.TryGet(contentRefMenuLast, out PublicContentPage publicContentPage)
                        || !publicContentPage.ShowLeftMenuOnlyOneParentPage
                        || publicContentPage is not (ArticlePage or SectionStartPage)) continue;

                    menuBeginNode = menuBeginNodeCheck;
                    break;
                }
            }

            var beginNodeRef = new ContentReference(menuBeginNode);

            //Construct all menu items (Left menu only show english link)
            var children = ContentRepo.GetChildren<PublicContentPage>(beginNodeRef,
                      new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                  .Where(t => t.VisibleInMenu && t.IsContentPublished()).ToList();


            var currentLevel = 1;
            foreach (var child in children)
            {
                allItems.Add(CreateMenuItemModel(currentPage, child, menuPath, currentLevel));
            }

            if (ContentRepo.TryGet<PublicContentPage>(beginNodeRef, out var parentItem))
            {
                model.StartingPage = CreateMenuItemModel(currentPage, parentItem, menuPath, currentLevel);
                model.CurrentPageIsStartingPage = parentItem.ContentLink.ID == currentPage.ContentLink.ID;
            }
        }

        model.AllItems = allItems;

        // Update the language links
        model.OtherLanguages = GetLanguageVersions(currentPage);

        return model;
    }

    /// <summary>
    /// Gets the language versions of the specified public content page. Only return the published version with their link.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <returns></returns>
    public static List<Tuple<string, string, bool>> GetLanguageVersions(PublicContentPage currentPage)
    {
        var result = new List<Tuple<string, string, bool>>();
        var otherLanguages = currentPage.ExistingLanguages;
        foreach (var culture in otherLanguages)
        {
            var languageBranch = LangBranchRepo.Load(culture);

            // Check if page is published in the culture
            var cultureVersion = ContentRepo.Get<PublicContentPage>(currentPage.ContentLink, culture);
            if (cultureVersion != null && cultureVersion.CheckPublishedStatus(PagePublishedStatus.Published))
                result.Add(new Tuple<string, string, bool>(languageBranch != null ? languageBranch.Name : culture.DisplayName,
                    UrlResolver.GetUrl(currentPage.ContentLink, culture.Name),
                    string.Equals(culture.Name, currentPage.Language.Name)));
        }

        return result;
    }

    /// <summary>
    /// Creates the mega menu item model.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <param name="menuItemPage">The menu item page.</param>
    /// <returns></returns>
    public static MenuItemModel CreateMegaMenuItemModel(PublicContentPage currentPage, MenuItemPage menuItemPage)
    {
        // Attempt to cache the mega menu item model to reduce the load.
        var cacheKey = string.Format(MegaMenuItemCacheKeyFormat, menuItemPage?.ContentLink.ID,
            menuItemPage?.Language.Name);

        MenuItemModel model;

        if (WebsiteCache.Get(cacheKey) is not MenuItemModel cachedMenuItemModel)
        {
            model = new MenuItemModel
            {
                Title = !string.IsNullOrWhiteSpace(menuItemPage.Heading) ? menuItemPage.Heading : menuItemPage.Name,
                TargetLink = menuItemPage.TargetLink,
                IsTabularDesign = menuItemPage.IsTabularDesign,
                IsDisregarded = menuItemPage.Disregarded,
                IsMoreMenu = menuItemPage.IsMoreMenu,
                SubItems = [],
                ColumnNumber = menuItemPage.ColumnNumber,
            };

            // Find the friendly url of the link & locate the content the url point to.
            ContentReference targetReference = null;
            if (menuItemPage.TargetLink != null)
            {
                var friendlyUrl = UrlResolver.GetUrl(new UrlBuilder(menuItemPage.TargetLink), ContextMode.Default);
                if (!string.IsNullOrEmpty(friendlyUrl))
                {
                    var routedContent = UrlResolver.Route(new UrlBuilder(friendlyUrl));

                    if (routedContent != null && routedContent.IsContentPublished())
                    {
                        model.TargetContent = targetReference = routedContent.ContentLink;
                        //model.IsActive = currentPage.ContentLink.CompareToIgnoreWorkID(routedContent.ContentLink);
                        model.IsExternalLink =
                            !(routedContent.Ancestors().Contains(ContentReference.StartPage?.ID.ToString())
                              || routedContent is MediaData ||
                              routedContent.ContentLink.CompareToIgnoreWorkID(ContentReference.StartPage));
                    }
                    else
                        model.IsExternalLink = true;
                }

                model.RemainingUrl = menuItemPage.TargetLink.ExtractRemainingPath();
            }

            // Insert the model into cache. This cache entry depend on the Menu Item Page & Target Link.
            WebsiteCache.Insert(cacheKey, model,
                WebsiteCache.GetCacheEvictionPolicy([menuItemPage.ContentLink, targetReference]));
        }
        else
        {
            // Deep clone is required, otherwise all thread will try to read/write the same object instance.
            model = new MenuItemModel
            {
                Title = cachedMenuItemModel.Title,
                TargetLink = cachedMenuItemModel.TargetLink,
                IsTabularDesign = cachedMenuItemModel.IsTabularDesign,
                IsDisregarded = cachedMenuItemModel.IsDisregarded,
                IsMoreMenu = cachedMenuItemModel.IsMoreMenu,
                SubItems = [],
                TargetContent = cachedMenuItemModel.TargetContent,
                IsExternalLink = cachedMenuItemModel.IsExternalLink,
                RemainingUrl = cachedMenuItemModel.RemainingUrl,
                ColumnNumber = cachedMenuItemModel.ColumnNumber,
            };
        }

        // Find child pages to construct the sub menu items
        // Sort the child pages base on parent sort subpages settings
        var childPages = new PageDataCollection(ContentRepo.GetChildren<MenuItemPage>(menuItemPage.ContentLink,
            new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())));
        var sortSubPagesSetting = menuItemPage.ChildSortOrder;
        new FilterSort(sortSubPagesSetting).Filter(childPages);

        if (childPages.Any())
        {
            if (menuItemPage.IsTabularDesign)
            {
                var subItems = CreateTabularMenuModel(currentPage, menuItemPage);
                model.SubItems = subItems;
            }
            else
            {
                foreach (var child in childPages)
                {
                    var subMenuItemModel = CreateMegaMenuItemModel(currentPage, child as MenuItemPage);
                    model.SubItems.Add(subMenuItemModel);
                }
            }
        }

        // If page is menu sub item page, add the link collection to its sub menu items.
        if (menuItemPage is not MenuSubItemPage menuSubItemPage) return model;

        if (menuSubItemPage.LinkColumn == null || !menuSubItemPage.LinkColumn.Any()) return model;
        
        // Attempt to cache the link column of Menu Sub Item page.
        var linkColumnCacheKey = string.Format(MegaMenuLinkColumnCacheKeyFormat, menuItemPage?.ContentLink.ID,
            menuItemPage?.Language.Name);
                
        if (WebsiteCache.Get(linkColumnCacheKey) is not List<MenuItemModel> linkColumn)
        {
            linkColumn = [];

            // Construct the dependent contents for the cache entry.
            var dependentContentLinks = new List<ContentReference>
            {
                menuSubItemPage.ContentLink
            };

            foreach (var link in menuSubItemPage.LinkColumn)
            {
                // If referenced permanent link ids has any item => this is an internal link to CMS content.
                if (link.ReferencedPermanentLinkIds != null && link.ReferencedPermanentLinkIds.Any())
                {
                    var targetContent = UrlResolver.Route(new UrlBuilder(link.Href));
                    if (targetContent != null && targetContent.IsContentPublished())
                    {

                        linkColumn.Add(new MenuItemModel
                        {
                            Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                            TargetContent = targetContent.ContentLink,
                            //IsActive = currentPage.ContentLink.CompareToIgnoreWorkID(targetContent.ContentLink),
                            IsExternalLink =
                                !(targetContent.Ancestors()
                                      .Contains(ContentReference.StartPage?.ID.ToString())
                                  || targetContent is MediaData ||
                                  targetContent.ContentLink.CompareToIgnoreWorkID(
                                      ContentReference.StartPage)),
                            RemainingUrl = link.ExtractRemainingPath(),
                            TargetAttribute = link.Target,
                        });

                        // Add the target content reference & ancestors into dependent contents
                        dependentContentLinks.Add(targetContent.ContentLink);
                        var ancestors = ContentRepo.GetAncestors(targetContent.ContentLink);
                        dependentContentLinks.AddRange(ancestors.Select(t => t.ContentLink));
                    }
                }
                else
                {
                    // If link item is an external link, it won't have target content
                    linkColumn.Add(new MenuItemModel
                    {
                        Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                        TargetLink = new Url(link.Href),
                        IsExternalLink = true,
                        RemainingUrl = link.ExtractRemainingPath(),
                        TargetAttribute = link.Target,
                    });
                }
            }

            // Insert the model into cache. This cache entry depend on the Menu Item Page & Target Link.
            WebsiteCache.Insert(linkColumnCacheKey, linkColumn, WebsiteCache.GetCacheEvictionPolicy(dependentContentLinks.ToArray()));
        }

        model.SubItems.AddRange(linkColumn);

        return model;
    }

    /// <summary>
    /// Expands the mega menu item if the current page is under this menu path.
    /// </summary>
    /// <param name="menuItem">The menu item.</param>
    /// <returns></returns>
    public static bool ExpandMegaMenuItem(MenuItemModel menuItem)
    {
        if (menuItem.IsActive)
        {
            menuItem.IsExpanded = true;
            return true;
        }

        if (menuItem.SubItems != null && menuItem.SubItems.Any())
        {
            foreach (var subMenuItem in menuItem.SubItems)
            {
                var isSubMenuItemActive = ExpandMegaMenuItem(subMenuItem);
                if (isSubMenuItemActive)
                {
                    menuItem.IsExpanded = true;
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the target link for the menu item.
    /// </summary>
    /// <param name="menuItem">The menu item.</param>
    /// <param name="forceMaster">If set to true, will generate link to master language version. 
    /// Otherwise, will generate link to current language with master language fallback. Default is false.</param>
    /// <returns></returns>
    public static string GetMenuLink(MenuItemModel menuItem, bool forceMaster = false)
    {
        // Attempt to get the context resolver to determine the context to cache the links
        IContextModeResolver contextModeResolver = null;
        try
        {
            contextModeResolver = ServiceLocator.Current.GetInstance<IContextModeResolver>();
        }
        catch (Exception)
        {
            // Cannot get the context mode resolver, it's possible that we're executing this method in background task
            // Without HTTP context, context mode resolver can't be initialized.
        }

        // Attempt to cache menu link to reduce call to UrlResolver.GetUrl()
        var siteSettings = SettingRepo.SiteSettings;
        var currentCulture = ContentLanguage.PreferredCulture;
        var cacheKey = $"MenuLinkCache_ContextMode:{contextModeResolver?.CurrentMode}_SiteSettingsPage:{siteSettings?.ContentLink.ID}_Language:{currentCulture?.Name}_TargetContent:{menuItem.TargetContent?.ID}_TargetLink:{menuItem.TargetLink}_ForceMaster:{forceMaster}";

        // Construct the cache entry dependency list
        var cacheDependentContents = new List<ContentReference>
        {
            siteSettings?.ContentLink
        };

        if (!(WebsiteCache.Get(cacheKey) is string menuLink))
        {
            menuLink = string.Empty;

            if (menuItem.TargetContent != null
                && menuItem.TargetContent != ContentReference.EmptyReference)
            {
                // Load master language version of the content & generate link to that master language.
                var loaderOptions = forceMaster
                    ? new LoaderOptions().Add(LanguageLoaderOption.MasterLanguage())
                    : new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster());
                if (ContentRepo.TryGet<PageData>(menuItem.TargetContent, loaderOptions, out var destinationContent)
                    && destinationContent.IsContentPublished())
                {
                    menuLink = UrlResolver.GetUrl(menuItem.TargetContent, destinationContent.Language.Name, null);
                }
                else
                {
                    menuLink = UrlResolver.GetUrl(menuItem.TargetContent);
                }

                // Add the target content & ancestors to the list of cache dependent contents
                cacheDependentContents.Add(menuItem.TargetContent);
                var ancestors = ContentRepo.GetAncestors(menuItem.TargetContent);
                cacheDependentContents.AddRange(ancestors.Select(t => t.ContentLink));
            }
            else
            {
                if (menuItem.TargetLink != null && !menuItem.TargetLink.IsEmpty())
                {
                    menuLink = UrlResolver.GetUrl(new UrlBuilder(menuItem.TargetLink), ContextMode.Default);
                }
            }

            WebsiteCache.Insert(cacheKey, menuLink,
                WebsiteCache.GetCacheEvictionPolicy(cacheDependentContents.ToArray()));
        }

        if (!string.IsNullOrWhiteSpace(menuLink)
            && !string.IsNullOrWhiteSpace(menuItem.RemainingUrl)
            && menuItem.TargetContent != null
            && menuItem.TargetContent != ContentReference.EmptyReference)
        {
            return $"{menuLink}{menuItem.RemainingUrl}";
        }

        return menuLink;
    }

    /// <summary>
    /// Gets the home page link on the top menu.
    /// </summary>
    /// <returns></returns>
    public static string GetHomePageLink()
    {
        var loaderOptions = new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster());
        if (ContentRepo.TryGet<PageData>(ContentReference.StartPage, loaderOptions, out var startPage))
        {
            return UrlResolver.GetUrl(startPage.ContentLink, startPage.Language.Name, null);
        }
        else
        {
            return "#";
        }
    }

    /// <summary>
    /// Creates the menu item model.
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <param name="targetPage">The target page.</param>
    /// <param name="currentPageAncestors">The current page ancestors.</param>
    /// <param name="currentLevel">The current level.</param>
    /// <returns></returns>
    public static MenuItemModel CreateMenuItemModel(PublicContentPage currentPage, PublicContentPage targetPage,
        List<string> currentPageAncestors, int currentLevel)
    {
        var model = new MenuItemModel
        {
            Title = targetPage.GetNavigationHeading(),
            TargetContent = targetPage.ContentLink,
            IsExpanded = currentPageAncestors.Contains(targetPage.ContentLink.ID.ToString())
                         || currentPage.ContentLink.CompareToIgnoreWorkID(targetPage.ContentLink),
            IsActive = currentPage.ContentLink.CompareToIgnoreWorkID(targetPage.ContentLink)
        };

        // Only populate the sub menu items if the current level hasn't reached max menu level.
        if (currentLevel < Global.MenuMaxLevel)
        {
            // Find children of the current page (Left menu only display english link)
            var children = ContentRepo.GetChildren<PublicContentPage>(targetPage.ContentLink,
                    new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                .Where(t => t.VisibleInMenu && t.IsContentPublished()).ToList();
            var subItems = new List<MenuItemModel>();

            // Increase current menu level by 1
            currentLevel++;

            foreach (var child in children)
            {
                subItems.Add(CreateMenuItemModel(currentPage, child,
                    currentPageAncestors, currentLevel));
            }

            model.SubItems = subItems;
        }

        return model;
    }

    /// <summary>
    /// Gets the left menu item CSS class.
    /// </summary>
    /// <param name="menuItem">The menu item.</param>
    /// <returns></returns>
    public static string GetLeftMenuItemCssClass(MenuItemModel menuItem)
    {
        var cssClass = menuItem.IsActive ? "is-selected" : string.Empty;
        cssClass += menuItem.IsExpanded ? " is-expanded" : string.Empty;
        cssClass += menuItem.SubItems != null && menuItem.SubItems.Any() ? " is-haschildren" : string.Empty;

        return cssClass;
    }

    /// <summary>
    /// Construct the application toggle menu items (appear before app launcher icon).
    /// </summary>
    /// <returns></returns>
    public static List<MenuItemModel> GetApplicationToggleItems()
    {
        // Add the current .com link
        var applicationToggleItems = new List<MenuItemModel>
        {
            new MenuItemModel
            {
                IsActive = true,
                Title = LocalizationService.Current.GetString("/topnavigation/labels/ericssoncom"),
                IsExternalLink = false,
                TargetContent = ContentReference.StartPage
            }
        };

        // Locate My Ericsson link
        if (!ContentReference.IsNullOrEmpty(SettingRepo.SiteSettings?.DashboardPage))
        {
            applicationToggleItems.Add(new MenuItemModel
            {
                IsActive = false,
                Title = LocalizationService.Current.GetString("/topnavigation/labels/myericsson"),
                IsExternalLink = false,
                TargetContent = SettingRepo.SiteSettings?.DashboardPage
            });
        }

        return applicationToggleItems;
    }

    public static List<MenuItemModel> CreateTabularMenuModel(PublicContentPage currentPage, MenuItemPage menuItemPage)
    {
        var model = new List<MenuItemModel>();

        var secondLevelMenuCollection = new PageDataCollection(ContentRepo.GetChildren<MenuItemPage>(menuItemPage.ContentLink,
            new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster())));

        if (secondLevelMenuCollection.Any())
        {
            foreach (var secondLevelMenu in secondLevelMenuCollection)
            {
                var secondLevelMenuItem = secondLevelMenu as MenuItemPage;

                var secondLevelMenuModel = new MenuItemModel
                {
                    Title = !string.IsNullOrWhiteSpace(secondLevelMenuItem.Heading) ? secondLevelMenuItem.Heading : secondLevelMenuItem.Name,
                    TargetLink = secondLevelMenuItem.TargetLink,
                    RemainingUrl = secondLevelMenuItem.TargetLink.ExtractRemainingPath()
                };

                // Attempt to cache the mega menu item model to reduce the load.
                var thirdLevelItemsCacheKey = string.Format(MegaMenuTabularMenuItemCacheKeyFormat,
                    secondLevelMenuItem?.ContentLink.ID, secondLevelMenuItem?.Language.Name);

                if (!(WebsiteCache.Get(thirdLevelItemsCacheKey) is List<MenuItemModel> thirdLevelItems))
                {
                    thirdLevelItems = [];

                    // Construct the cache entry dependency lists.
                    var dependentRootReferences = new List<ContentReference>()
                    {
                        secondLevelMenuItem.ContentLink
                    };
                    var dependentContentReferences = new List<ContentReference>()
                    {
                        secondLevelMenuItem.ContentLink
                    };

                    var secondLevelChildren = new PageDataCollection(ContentRepo.GetChildren<MenuSubItemPage>(
                            secondLevelMenu.ContentLink,
                            new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                        .Where(t => t.IsContentPublished() && !t.HideChildren));

                    // fourth level exists
                    if (secondLevelChildren.Any())
                    {
                        foreach (var child in secondLevelChildren)
                        {
                            var thirdLevelMenuSubItemPage = child as MenuSubItemPage;

                            thirdLevelItems.Add(new MenuItemModel
                            {
                                Title = !string.IsNullOrWhiteSpace(thirdLevelMenuSubItemPage.Heading)
                                    ? thirdLevelMenuSubItemPage.Heading
                                    : thirdLevelMenuSubItemPage.Name,
                                TargetLink = thirdLevelMenuSubItemPage.TargetLink,
                                SubItems = thirdLevelMenuSubItemPage.LinkColumn.ConvertToMenuItemModel(),
                                ColumnNumber = thirdLevelMenuSubItemPage.ColumnNumber,
                            });
                        }
                    }
                    //Begin populate third level menu items
                    else if (secondLevelMenuItem is MenuSubItemPage { LinkColumn: not null } menuSubItemPage && 
                        menuSubItemPage.LinkColumn.Any() && 
                        !secondLevelMenuItem.HideChildren)
                    {
                        foreach (var link in menuSubItemPage.LinkColumn)
                        {
                            // If referenced permanent link ids has any item => this is an internal link to CMS content.
                            if (link.ReferencedPermanentLinkIds != null && link.ReferencedPermanentLinkIds.Any())
                            {
                                var targetContent = UrlResolver.Route(new UrlBuilder(link.Href));
                                if (targetContent != null)
                                {
                                    if (targetContent.IsContentPublished())
                                        thirdLevelItems.Add(new MenuItemModel
                                        {
                                            Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                                            TargetContent = targetContent.ContentLink,
                                            IsActive = currentPage.ContentLink.CompareToIgnoreWorkID(targetContent.ContentLink),
                                            IsExternalLink = !(targetContent.Ancestors().Contains(ContentReference.StartPage?.ID.ToString())
                                                               || targetContent is MediaData || targetContent.ContentLink.CompareToIgnoreWorkID(ContentReference.StartPage)),
                                            RemainingUrl = link.ExtractRemainingPath(),
                                            TargetAttribute = link.Target
                                        });

                                    // Add the content reference & ancestor to cache entry dependency list
                                    dependentContentReferences.Add(targetContent.ContentLink);
                                    var ancestors = ContentRepo.GetAncestors(targetContent.ContentLink);
                                    dependentContentReferences.AddRange(ancestors.Select(t => t.ContentLink));
                                }
                            }
                            else
                            {
                                // If link item is an external link, it won't have target content
                                thirdLevelItems.Add(new MenuItemModel
                                {
                                    Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                                    TargetLink = new Url(link.Href),
                                    IsExternalLink = true,
                                    RemainingUrl = link.ExtractRemainingPath(),
                                    TargetAttribute = link.Target
                                });
                            }
                        }
                    }
                    // Find the friendly url of the link & locate the content the url point to.
                    else if (secondLevelMenuItem.TargetLink != null && !secondLevelMenuItem.HideChildren)
                    {
                        var routedContent = UrlResolver.Route(new UrlBuilder(secondLevelMenuModel.TargetLink));

                        if (routedContent != null && routedContent.ContentLink != null)
                        {
                            // Add the routed content to cache entry dependency list
                            dependentContentReferences.Add(routedContent.ContentLink);
                            dependentRootReferences.Add(routedContent.ContentLink);

                            var targetLinkDescendants = new PageDataCollection(ContentRepo.GetChildren<PublicContentPage>(
                                    routedContent.ContentLink,
                                    new LoaderOptions().Add(LanguageLoaderOption.FallbackWithMaster()))
                                .Where(t => t.VisibleInMenu && t.IsContentPublished()));

                            if (targetLinkDescendants.Any())
                            {
                                foreach (var descendant in targetLinkDescendants)
                                {
                                    // Add the child page to cache entry dependency list
                                    dependentContentReferences.Add(descendant.ContentLink);

                                    PageShortcutType propertyLinkType = descendant.LinkType;

                                    //Redirected pages should not display
                                    if (propertyLinkType == PageShortcutType.Shortcut ||
                                        propertyLinkType == PageShortcutType.External)
                                    {
                                        continue;
                                    }

                                    var thirdLevelMenuModel = new MenuItemModel
                                    {
                                        Title = descendant.Name,
                                        TargetLink = UrlResolver.GetUrl(descendant.ContentLink),
                                    };

                                    thirdLevelItems.Add(thirdLevelMenuModel);
                                }
                            }
                        }
                    }

                    // Insert the list of third level items to the cache.
                    WebsiteCache.Insert(thirdLevelItemsCacheKey, thirdLevelItems, WebsiteCache.GetCacheEvictionPolicy(dependentRootReferences, dependentContentReferences));
                }

                secondLevelMenuModel.SubItems = thirdLevelItems;

                model.Add(secondLevelMenuModel);
            }
        }

        return model;
    }

    /// <summary>
    /// Gets the first name of the user from the claims identity.
    /// </summary>
    /// <param name="identity">The identity.</param>
    /// <returns></returns>
    public static string GetUserFirstName(IIdentity identity)
    {
        if (identity is ClaimsIdentity claimsIdentity)
        {
            var givenNameClaim = claimsIdentity.FindAll(t => t.Type == ClaimTypes.GivenName).FirstOrDefault();
            if (givenNameClaim != null)
                return givenNameClaim.Value;

            return identity.Name;
        }

        return identity.Name;
    }

    /// <summary>
    /// Gets the display name of the user from the claims identity.
    /// </summary>
    /// <param name="identity">The identity.</param>
    /// <returns></returns>
    public static string GetUserDisplayName(IIdentity identity)
    {
        if (identity is ClaimsIdentity claimsIdentity)
        {
            var givenName = GetUserFirstName(identity);
            var surnameClaim = claimsIdentity.FindAll(t => t.Type == ClaimTypes.Surname).FirstOrDefault();
            if (surnameClaim != null)
                return $"{givenName} {surnameClaim.Value}";

            return givenName;
        }

        return identity.Name;
    }

    /// <summary>
    /// Check url is internal link or not.
    /// </summary>
    /// <param name="url">url.</param>
    /// <returns></returns>
    public static bool CheckInternalLink(Url url)
    {
        var urlBuilder = new UrlBuilder(url);
        var publicContentPage = UrlResolver.Route(urlBuilder) as PublicContentPage;
        return publicContentPage != null;
    }

    /// <summary>
    /// Check link in LinkItemCollection is internal link or not.
    /// </summary>
    /// <param name="linkItemCollection">url.</param>
    /// <returns></returns>
    public static bool CheckInternalLinkForLinkItemCollection(LinkItemCollection linkItemCollection)
    {
        foreach (var link in linkItemCollection)
        {
            var href = link.Href;
            if (!string.IsNullOrEmpty(href))
            {
                var urlBuild = new UrlBuilder(href);
                var contentPage = UrlResolver.Route(urlBuild) as PublicContentPage;
                var checkIsInternal = contentPage != null;
                if (!checkIsInternal)
                    return false;
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Gets the Links for dropdownlist on SimpleHero
    /// </summary>
    /// <param name="currentPage">The current page.</param>
    /// <param name="cultureInfo">The current language.</param>
    /// <returns></returns>
    public static IEnumerable<LinkItem> GetSimilarLinks(PublicContentPage currentPage, CultureInfo cultureInfo)
    {
        if (currentPage is not IHasHeroSection currentPageWithHeroSection)
            return new List<LinkItem>();

        if (currentPageWithHeroSection.HeroSection == null)
            return new List<LinkItem>();

        var contentAreaItem = currentPageWithHeroSection.HeroSection?.FilteredItems?.FirstOrDefault();
        if (contentAreaItem == null)
            return new List<LinkItem>();

        if (!ContentRepo.TryGet<SimpleHeroBlock>(contentAreaItem.ContentLink, out var simpleHeroBlock))
            return new List<LinkItem>();

        var contentRefOfSimpleHeroBlock = (simpleHeroBlock as IContent).ContentLink;

        var cacheKey = $"Cache_GetSimilarLinks:{currentPage.ContentLink.ID}_language:{cultureInfo.Name}";

        if (WebsiteCache.Get(cacheKey) is List<LinkItem> linkItems)
            return linkItems.ToList();

        var referenceInformations = ContentRepo.GetReferencesToContent(contentRefOfSimpleHeroBlock, false).ToList();

        var publicContentPages = new List<PublicContentPage>();

        if (referenceInformations.Any())
        {
            publicContentPages = ContentRepo.GetItems(referenceInformations.Select(c => c.OwnerID), cultureInfo).OfType<PublicContentPage>().ToList();
            publicContentPages = publicContentPages.OrderByDescending(m => m.ContentLink.ID).ToList();
        }

        if (simpleHeroBlock.Links != null)
        {
            foreach (var item in simpleHeroBlock.Links)
            {
                var urlBuilder = new UrlBuilder(item.Href);
                var contentPage = UrlResolver.Route(urlBuilder) as PublicContentPage;
                if (contentPage == null) continue;
                publicContentPages.Add(contentPage);
            }
        }

        publicContentPages = publicContentPages.DistinctBy(m => m.ContentLink.ID).ToList();

        var currentIndex = publicContentPages.FindIndex(m => m.ContentLink.ID == currentPage.ContentLink.ID);

        if (currentIndex != -1)
            (publicContentPages[currentIndex], publicContentPages[0]) = (publicContentPages[0], publicContentPages[currentIndex]);

        linkItems = new List<LinkItem>();

        foreach (var item in publicContentPages)
        {
            var linkItem = new LinkItem
            {
                Href = UrlResolver.GetUrl(item.ContentLink),
                Text = item.GetPageListingHeading()
            };
            linkItems.Add(linkItem);
        }

        WebsiteCache.Insert(cacheKey, linkItems, WebsiteCache.GetCacheEvictionPolicy());

        return linkItems.ToList();
    }

    public static List<List<MenuItemModel>> GenerateMenuColumn(List<MenuItemModel> menuItems, int numberOfColumn)
    {
        var itemsPerColumn = (int)Math.Ceiling((double)menuItems.Count / numberOfColumn);
        
        return menuItems
            .Select((item, index) => new { item, index })
            .GroupBy(x => x.index / itemsPerColumn)
            .Select(group => group.Select(x => x.item).ToList())
            .ToList();
    }

    public static List<MenuItemModel> ConvertToMenuItemModel(this LinkItemCollection linkItemCollection)
    {
        List<MenuItemModel> menuItems = [];
        
        if(linkItemCollection == null || linkItemCollection.Count == 0)
            return menuItems;
        
        foreach (var link in linkItemCollection)
        {
            if (link.ReferencedPermanentLinkIds != null &&
                link.ReferencedPermanentLinkIds.Any())
            {
                var targetContent = UrlResolver.Route(new UrlBuilder(link.Href));

                if (targetContent != null && targetContent.IsContentPublished())
                {
                    menuItems.Add(new MenuItemModel
                    {
                        Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                        TargetContent = targetContent.ContentLink,
                        IsExternalLink = !(targetContent.Ancestors().Contains(ContentReference.StartPage?.ID.ToString())
                                           || targetContent is MediaData ||
                                           targetContent.ContentLink.CompareToIgnoreWorkID(ContentReference.StartPage)),
                        RemainingUrl = link.ExtractRemainingPath()
                    });
                }
            }
            else
            {
                menuItems.Add(new MenuItemModel
                {
                    Title = !string.IsNullOrWhiteSpace(link.Text) ? link.Text : string.Empty,
                    TargetLink = new Url(link.Href),
                    IsExternalLink = true,
                    RemainingUrl = link.ExtractRemainingPath(),
                    TargetAttribute = link.Target,
                });
            }
        }
        
        return menuItems;
    }
}