using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Provide collection of user search condition which is used in visitor group
    /// </summary>
    public class UserSearchTypeSelectionFactory : EPiServer.Personalization.VisitorGroups.ISelectionFactory
    {
        public IEnumerable<SelectListItem> GetSelectListItems(Type propertyType)
        {
            List<SelectListItem> selectItems = new List<SelectListItem>
            {
                new SelectListItem { Value = UserSearchTypeValue.Company, Text = "Company" },
                new SelectListItem { Value = UserSearchTypeValue.Email, Text = "Email domain" },
                new SelectListItem { Value = UserSearchTypeValue.Name, Text = "Name"},
                new SelectListItem { Value = UserSearchTypeValue.PortalAccountName, Text = "Portal account name" },
                new SelectListItem { Value = UserSearchTypeValue.PortalAccountIsPartner, Text = "Portal account - is partner? (yes/no)" },
                new SelectListItem { Value = UserSearchTypeValue.PortalAccountIsSupplier, Text = "Portal account - is supplier? (yes/no)" },
            };

            return selectItems;
        }

        public static class UserSearchTypeValue
        {
            public const string Company = "Company";
            public const string Email = "Email";
            public const string Name = "Name";
            public const string PortalAccountName = "PortalAccountName";
            public const string PortalAccountIsSupplier = "PortalAccountIsSupplier";
            public const string PortalAccountIsPartner = "PortalAccountIsPartner";
        }
    }
}