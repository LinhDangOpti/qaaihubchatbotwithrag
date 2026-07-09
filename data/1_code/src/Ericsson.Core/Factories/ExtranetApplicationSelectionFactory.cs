using System;
using System.Collections.Generic;
using System.Linq;
using EPiServer.Personalization.VisitorGroups;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace Ericsson.Core.Factories;

public class ExtranetApplicationSelectionFactory : ISelectionFactory
{
    private readonly IBusinessPortalFeedService _businessPortalFeedService =
        ServiceLocator.Current.GetService<IBusinessPortalFeedService>();

    public IEnumerable<SelectListItem> GetSelectListItems(Type propertyType)
    {
        var data = _businessPortalFeedService.GetAllApplicationList().Result;
        return data.Select(x => new SelectListItem()
        {
            Value = x.SystemId.ToString(),
            Text = x.Name
        }).ToList();
    }
}