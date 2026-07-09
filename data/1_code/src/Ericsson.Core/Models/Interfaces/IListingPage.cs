using System.Collections.Generic;

namespace Ericsson.Core.Models.Interfaces
{
    public interface IListingPage
    {
        public IList<string> ParametersToKeep { get; }

        public IList<string> FollowParameters { get; }
    }
}
