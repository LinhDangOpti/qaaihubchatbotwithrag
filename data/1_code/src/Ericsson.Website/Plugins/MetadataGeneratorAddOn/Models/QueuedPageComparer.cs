using System;
using System.Collections.Generic;
using EPiServer.Core;

namespace Ericsson.Website.Plugins.MetadataGeneratorAddOn.Models
{
    public class QueuedPageComparer : IEqualityComparer<PageData>
    {
        public static readonly QueuedPageComparer Comparer = new();
        public bool Equals(PageData x, PageData y)
        {
            if (ReferenceEquals(x, y))
                return true;
            if (ReferenceEquals(x, null))
                return false;
            if (ReferenceEquals(y, null))
                return false;
            if (x.GetType() != y.GetType())
                return false;
            return x.ContentLink.ID == y.ContentLink.ID && x.Language.Name == y.Language.Name;
        }

        public int GetHashCode(PageData obj)
        {
            return HashCode.Combine(obj.ContentLink.ID, obj.Language.Name);
        }
    }
}
