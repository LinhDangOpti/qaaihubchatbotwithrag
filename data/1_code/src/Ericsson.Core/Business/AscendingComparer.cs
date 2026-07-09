#nullable enable
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Business
{
    internal class AscendingComparer<T> : IComparer<T> where T : IComparable
    {
        /// <summary>
        /// Null values float to the top.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public int Compare(T? x, T? y)
        {
            if (x == null || y == null)
            {
                return -1;
            }

            return x.CompareTo(y);
        }
    }
}