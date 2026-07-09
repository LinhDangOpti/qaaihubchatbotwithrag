using EPiServer.Core;
using EPiServer.Find;
using EPiServer.Find.Api.Querying;
using EPiServer.Find.Api.Querying.Filters;
using System.Collections.Generic;

namespace Ericsson.Core.Business.Extensions
{
    /// <summary>
    /// Extensions for EPiServer Find filter builder
    /// </summary>
    public static class FindFilterBuilderExtensions
    {
        public static DelegateFilterBuilder Exists(this IEnumerable<ContentReference> value)
        {
            return new DelegateFilterBuilder(field => (Filter)new ExistsFilter(field));
        }

        public static DelegateFilterBuilder Exists(this ContentReference value)
        {
            return new DelegateFilterBuilder(field => (Filter)new ExistsFilter(field));
        }


        public static DelegateFilterBuilder Count(
            this IEnumerable<ContentReference> value,
            int valueToMatch)
        {
            return new DelegateFilterBuilder(field => (Filter)new ScriptFilter("namedfieldvalueslengthfilter", new Dictionary<string, object>()
            {
                {
                    "field_name",
                    field
                },
                {
                    "expected_length",
                    valueToMatch
                }
            }));
        }

        public static IQueriedSearch<T> AddWildCardQuery<T>(this ITypeSearch<T> search, string query)
        {
            return search.For<T>(query, q => q.Query = string.Concat("*", query, "*"));
        }
    }
}
