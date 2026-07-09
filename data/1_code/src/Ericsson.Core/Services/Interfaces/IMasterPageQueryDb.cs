using Ericsson.Core.Models.EpiQueries;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces
{
    public interface IMasterPageQueryDb
    {
        /// <summary>
        /// query all master page by condition
        /// </summary>
        /// <param name="query">master page query</param>
        /// <param name="totalRows">total row of current query</param>
        /// <returns>list master page satisfy query</returns>
        public IEnumerable<MasterPageQueryResults> Get(MasterPageQuery query, out int totalRows);
    }
}
