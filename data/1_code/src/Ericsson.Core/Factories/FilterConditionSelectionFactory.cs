using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Factories
{
    /// <summary>
    /// Define condition options when comparing in visitor group
    /// </summary>
    public class FilterConditionSelectionFactory : EPiServer.Personalization.VisitorGroups.ISelectionFactory
    {
        public IEnumerable<SelectListItem> GetSelectListItems(Type propertyType)
        {
            List<SelectListItem> selectItems = new List<SelectListItem>
            {
                new SelectListItem { Value = FilterConditionValue.Equal, Text = "Equal" },
                new SelectListItem { Value = FilterConditionValue.NotEqual, Text = "Not Equal" },
                new SelectListItem { Value = FilterConditionValue.StartsWith, Text = "Starts With" },
                new SelectListItem { Value = FilterConditionValue.EndsWith, Text = "Ends With" },
                new SelectListItem { Value = FilterConditionValue.Include, Text = "Include" },
                new SelectListItem { Value = FilterConditionValue.Exclude, Text = "Exclude" },
            };

            return selectItems;
        }

        public class FilterConditionValue
        {
            public const string Equal = "Equal";
            public const string NotEqual = "NotEqual";
            public const string StartsWith = "StartsWith";
            public const string EndsWith = "EndsWith";
            public const string Include = "Include";
            public const string Exclude = "Exclude";
        }
    }
}