using Ericsson.Core.Models.Dds;
using System;
using System.Collections.Generic;

namespace Ericsson.Core.Services.Interfaces.Dds
{
    /// <summary>
    /// Interface for a base service which provides access to items stored in Dynamic Data Store (DDS).
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IBaseDdsService<T> where T: BaseDynamicDataModel
    {
        /// <summary>
        /// Lists all items in the store of the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        List<T> ListAll();

        /// <summary>
        /// Gets the item with specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        T Get(Guid id);

        /// <summary>
        /// Create or Update new item.
        /// </summary>
        /// <param name="item"></param>
        void Save(T item);

        /// <summary>
        /// Delete the item. Id property must be set.
        /// </summary>
        /// <param name="item"></param>
        void Delete(T item);

        /// <summary>
        /// Delete the item by its Id
        /// </summary>
        /// <param name="id"></param>
        void Delete(Guid id);

        /// <summary>
        /// Deletes all items in the store.
        /// </summary>
        void DeleteAll();

    }
}
