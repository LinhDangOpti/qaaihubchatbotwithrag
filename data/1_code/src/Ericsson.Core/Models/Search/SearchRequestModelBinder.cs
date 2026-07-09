using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;

namespace Ericsson.Core.Models.Search
{
    public class SearchRequestModelBinder : IModelBinder
    {
        private static readonly char[] TrimChars = 
        {
            /* white-space, tab, horizontal or vertical space in typography: https://en.wikipedia.org/wiki/Whitespace_character */
            '\u0009', '\u000A', '\u000B', '\u000C', '\u000D', '\u0020', '\u0085', '\u00A0', '\u1680', '\u2000'
            , '\u2001', '\u2002', '\u2003', '\u2004', '\u2005', '\u2006', '\u2007', '\u2008', '\u2009', '\u200A'
            , '\u2028', '\u2029', '\u202F', '\u205F', '\u3000'
        };

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var reqModel = new WebsiteSearchBaseRequest();
            var valueProvider = bindingContext.ValueProvider;

            var valResult = valueProvider.GetValue("q");
            reqModel.Query = valResult.Values.ToString().Trim(TrimChars);

            valResult = valueProvider.GetValue("p");
            var pageIndex = 1;
            if (int.TryParse(valResult.Values.ToString(), out pageIndex) && pageIndex > 0)
                reqModel.Page = pageIndex;

            valResult = valueProvider.GetValue("sort");
            if (!string.IsNullOrWhiteSpace(valResult.Values.ToString()))
                reqModel.Sort = valResult.Values.ToString();

            return Task.FromResult(reqModel);
        }
    }
}