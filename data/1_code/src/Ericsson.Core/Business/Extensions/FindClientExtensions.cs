using System;
using System.Linq.Expressions;
using EPiServer.Find;
using EPiServer.Find.Framework;
using Ericsson.Core.Models.Pages.Abstractions;

namespace Ericsson.Core.Business.Extensions;

public static class FindClientExtensions
{
    
    public static string GetFieldNameInFind<T>(this IClient client, Expression<Func<T, string>> fieldSelector,
        FindFieldType findFieldType = FindFieldType.Standard)
    {
        return findFieldType switch
        {
            FindFieldType.Standard => client.Conventions.FieldNameConvention.GetFieldNameForAnalyzed(
                fieldSelector),
            FindFieldType.Lowercase => client.Conventions.FieldNameConvention.GetFieldNameForLowercase(
                fieldSelector),
            _ => SearchClient.Instance.Conventions.FieldNameConvention.GetFieldNameForAnalyzed(fieldSelector)
        };
    }
        
    public enum FindFieldType
    {
        Standard,
        Lowercase
    }
    
}