using Microsoft.Extensions.Primitives;

namespace Ericsson.Core.Helpers
{
    public static class StringValuesExtensions
    {
        public static StringValues Fallback(this StringValues value, StringValues fallback)
        {
            return value != StringValues.Empty ? value : fallback;
        }
    }
}
