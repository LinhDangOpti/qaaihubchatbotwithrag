using System.Collections.Generic;
using System.Linq;
using EPiServer.Data.Dynamic;
using EPiServer.ServiceLocation;
using Ericsson.Core.Models.Dds;

namespace Ericsson.Core.Services.UpdateContentServices;

public interface ILinkChangesStoreService
{
    public void AddChangesLinkConfig(LinkChangesConfigurationBase config);

    public void DeleteLinkConfig(LinkChangesConfigurationBase config);

    public IList<LinkChangesConfigurationBase> GetLinksConfig();
}

[ServiceConfiguration(ServiceType = typeof(ILinkChangesStoreService), Lifecycle = ServiceInstanceScope.Scoped)]
public class LinkChangesStoreService : ILinkChangesStoreService
{
    protected DynamicDataStore Store =>
        DynamicDataStoreFactory.Instance.GetStore(typeof(LinkChangesConfigurationBase));

    public void AddChangesLinkConfig(LinkChangesConfigurationBase config)
    {
        Store.Save(config);
    }

    public void DeleteLinkConfig(LinkChangesConfigurationBase config)
    {
        Store.Delete(config);
    }

    public IList<LinkChangesConfigurationBase> GetLinksConfig()
    {
        var data = Store.LoadAll().OfType<LinkChangesConfigurationBase>().ToList();
        return data;
    }
}