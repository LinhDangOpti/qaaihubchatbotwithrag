using EPiServer.Data.Dynamic;
using Ericsson.Core.Models.Dds;
using Ericsson.Core.Services.Interfaces.Dds;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Services.Implementations.Dds
{
    /// <inheritdoc />
    /// <summary>
    /// Base class for all data access layer service of DDS types.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseDdsService<T> : IBaseDdsService<T> where T : BaseDynamicDataModel
    {
        private readonly DynamicDataStoreFactory _ddsFactory;

        public BaseDdsService(DynamicDataStoreFactory ddsFactory)
        {
            this._ddsFactory = ddsFactory;
        }

        /// <inheritdoc />
        /// <summary>
        /// Lists all items in the store of the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public List<T> ListAll()
        {
            using (var store = _ddsFactory.CreateStore(typeof(T)))
            {
                var list = store.Items<T>().ToList();
                return list;
            }
        }

        /// <inheritdoc />
        /// <summary>
        /// Gets the item with specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public T Get(Guid id)
        {
            var store = _ddsFactory.CreateStore(typeof(T));
            var item = store.Load<T>(id);
            store.Dispose();
            return item;
        }

        /// <inheritdoc />
        /// <summary>
        /// Create or Update new item.
        /// </summary>
        /// <param name="item"></param>
        public void Save(T item)
        {
            var store = _ddsFactory.CreateStore(typeof(T));
            store.Save(item);
            store.Dispose();
        }

        /// <inheritdoc />
        /// <summary>
        /// Delete the item. Id property must be set.
        /// </summary>
        /// <param name="item"></param>
        public void Delete(T item)
        {
            var store = _ddsFactory.CreateStore(typeof(T));
            store.Delete(item.Id);
            store.Dispose();
        }

        /// <inheritdoc />
        /// <summary>
        /// Delete the item by its Id
        /// </summary>
        /// <param name="id"></param>
        public void Delete(Guid id)
        {
            var store = _ddsFactory.CreateStore(typeof(T));
            store.Delete(id);
            store.Dispose();
        }

        /// <inheritdoc />
        /// <summary>
        /// Deletes all items in the store.
        /// </summary>
        public void DeleteAll()
        {
            var store = _ddsFactory.CreateStore(typeof(T));
            store.DeleteAll();
            store.Dispose();
        }
    }
}
