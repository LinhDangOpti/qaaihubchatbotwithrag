using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business
{
    /// <summary>
    /// A list contains unique values if there's any null value, it will be at the top of the list.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AscendingSortedSet<T> : SortedSet<T> where T : IComparable
    {
        /// <summary>
        /// Throws exception if data is null.
        /// </summary>
        /// <param name="data"></param>
        /// <exception cref="System.ArgumentNullException">data is null.</exception>
        public AscendingSortedSet(IEnumerable<T> data) : base(data, new AscendingComparer<T>())
        {
        }
    }
}
