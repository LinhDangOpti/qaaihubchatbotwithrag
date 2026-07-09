using EPiServer.Core;
using Ericsson.Core.ContentProviders.Constants;
using Ericsson.Core.ContentProviders.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Ericsson.Core.ContentProviders.PropertyDefinition;

public interface IMappedProvider
{
    [Required]
    public ContentReference ToFolder { get; set; }
    public ContentReference FromFolder { get; set; }
    public IList<ContentReference> ChildrenReferences { get; set; }
    public string GetChildrenUniqueString()
    {
        if (ChildrenReferences?.Any() == true)
        {
            return string.Join(",",
                ChildrenReferences.OrderBy(m => m.ID).Select(m => m.ID).ToList());
        }
        else
        {
            return FromFolder?.ID.ToString();
        }
    }

    public IList<ContentReference> GetListChildren(bool includeMappedFolder = false)
    {
        if (ChildrenReferences?.Any() == true)
        {
            return ChildrenReferences;
        }

        var children = ProviderHelper.ContentRepository.GetChildren<IContent>(FromFolder).Select(m => m.ContentLink).ToList();
        if (includeMappedFolder)
        {
            children.Add(FromFolder);
        }

        return children;
    }

    public string GetProviderKey() => $"{ProviderConstant.ProviderKeyPrefix}{ToFolder.ID}";
    public string GetComparedString() => $"{ToFolder.ID}_{GetChildrenUniqueString()}";

}

public class MappedProviderComparer : IEqualityComparer<IMappedProvider>
{
    public bool Equals(IMappedProvider x, IMappedProvider y)
    {
        if (ReferenceEquals(x, y))
            return true;
        if (ReferenceEquals(x, null))
            return false;
        if (ReferenceEquals(y, null))
            return false;
        return x.GetType() == y.GetType() && x.GetComparedString().Equals(y.GetComparedString());
    }

    public int GetHashCode(IMappedProvider obj)
    {
        return HashCode.Combine(obj.GetComparedString());
    }
}