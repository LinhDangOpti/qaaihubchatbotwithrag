#nullable enable
using System.Collections.Generic;
using EPiServer;
using EPiServer.Core;
using EPiServer.ServiceLocation;
using EPiServer.SpecializedProperties;
using Ericsson.Core.Services.ContentsUpdate.PropertiesHandlers.Bases;

namespace Ericsson.Core.Services.ContentsUpdate;

/// <summary>
/// Get service to execute update reference
/// Each service has its own way to update references.
/// </summary>
public class PropertyReferenceServicesResolver
{
    public static IReferencedPropertyService? CreateService(object? property, bool isExternalLink)
    {
        if (property == null)
        {
            return null;
        }
        if (isExternalLink)
        {
            return CreateExternalService(property);
        }

        return CreateInternalService(property);
    }

    public static IReferencedPropertyService? CreateInternalService(object property)
    {
        return property switch
        {
            ContentArea => ServiceLocator.Current.GetInstance<BaseInternalLinkPropertyService<ContentArea>>(),
            ContentReference => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<ContentReference>>(),
            IList<ContentReference> => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<IList<ContentReference>>>(),
            LinkItem => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<LinkItem>>(),
            LinkItemCollection => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<LinkItemCollection>>(),
            Url => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<Url>>(),
            XhtmlString => ServiceLocator.Current
                .GetInstance<BaseInternalLinkPropertyService<XhtmlString>>(),

            _ => null
            // throw new NotSupportedException("Property value type is not supported")
        };
    }

    public static IReferencedPropertyService? CreateExternalService(object property)
    {
        var serviceLocator = ServiceLocator.Current;
        return property switch
        {
            LinkItem => serviceLocator.GetInstance<BaseExternalLinkPropertyService<LinkItem>>(),
            LinkItemCollection => serviceLocator
                .GetInstance<BaseExternalLinkPropertyService<LinkItemCollection>>(),
            Url => serviceLocator
                .GetInstance<BaseExternalLinkPropertyService<Url>>(),
            XhtmlString => serviceLocator
                .GetInstance<BaseExternalLinkPropertyService<XhtmlString>>(),

            _ => null
            // throw new NotSupportedException("Property value type is not supported")
        };
    }
}