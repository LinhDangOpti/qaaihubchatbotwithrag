using System;
using System.Collections.Generic;
using System.Reflection;
namespace Ericsson.Core.Models.Translation
{
    public class ListProperty
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public List<ListPropertyItem> Items { get; set; } = new();
    }

    public class ListPropertyItem
    {
        public string DisplayName { get; set; }
        public PropertyInfo PropertyInfo { get; set; }
    }
}