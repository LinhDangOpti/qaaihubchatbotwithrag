using EPiServer.Security;
using EPiServer.Shell.Navigation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.ContentProviders.AdminMenu;

/// <summary>
/// Using to modify the menu shown in CMS UI
/// </summary>
public class CustomMenuAssembler : MenuAssembler
{
    // Admin button path with desired sort index
    private Dictionary<string, int> cmsMenuItems = new()
    {
        {"/global/cms/visitorgroups", 10},
        {"/global/cms/dashboard", 20},
        {"/global/cms/Home", 30},
        {"/global/cms/report", 40},
        {"/global/cms/admin", 50},
        {"/global/cms/cdn-manager", 60},
        {"/global/cms/editor-plugins", 70},
        {"/global/cms/languagemanager", 80},
        {"/global/cms/customplugins", 90},
        {"/global/cms/adminplugins", 100},
        {"/global/cms/adminreports", 110}
    };

    public CustomMenuAssembler(IEnumerable<IMenuProvider> menuProviders, IHttpContextAccessor container) : base(
        menuProviders, container)
    {
    }

    /// <summary>
    /// Restrict the access to 'Reports' and 'Custom Reports' in the CMS, so that only Admin and agency-hub-web users have access to them
    /// Changing the sort order of menu item following alphabetical order
    /// </summary>
    /// <param name="parentPath"></param>
    /// <param name="relativeDepth"></param>
    /// <returns></returns>
    public override IEnumerable<MenuItem> GetMenuItems(string parentPath, int relativeDepth)
    {
        var menuItems = base.GetMenuItems(parentPath, relativeDepth).ToList();

        // Set new sort index for menu item
        foreach (var item in menuItems.Where(x => x.Depth == 3))
        {
            if (cmsMenuItems.TryGetValue(item.Path, out var index))
            {
                item.SortIndex = index;
            }
        }

        // Set new sort index for admin sub menu because admin sub menus' sort indexes are set up by Episerver
        var adminSubMenuSortIndex = 1;
        foreach (var item in menuItems.Where(x => x.Depth > 3).OrderBy(x => x.Text))
        {
            item.SortIndex = adminSubMenuSortIndex;
            adminSubMenuSortIndex++;
        }

        // Remove report menu for non admin users
        if (!PrincipalInfo.CurrentPrincipal.IsInRole(Global.CmsRole.Administrators) &&
            !PrincipalInfo.CurrentPrincipal.IsInRole(Global.CmsRole.HubWeb))
        {
            var reportItem = menuItems.FirstOrDefault(x => x.Path.Equals("/global/cms/report", StringComparison.OrdinalIgnoreCase));
            if (reportItem != null)
            {
                menuItems.Remove(reportItem);
            }
        }

        return menuItems;
    }
}