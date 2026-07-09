using EPiServer.Framework.Cache;
using EPiServer.Personalization.VisitorGroups;
using EPiServer.ServiceLocation;
using Ericsson.Core.Services.Interfaces.Caching;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ericsson.Core.Business.VisitorGroups
{
    /// <summary>
    /// The repository to cache visitor group
    /// </summary>
    [ServiceConfiguration(typeof(CacheableVisitorGroupRepository), FactoryMember = "Instance")]
    public class CacheableVisitorGroupRepository
    {
        private static CacheableVisitorGroupRepository _instance;

        public static CacheableVisitorGroupRepository Instance
        {
            get => _instance ??= new CacheableVisitorGroupRepository();
            set => _instance = value;
        }

        private readonly ISynchronizedObjectInstanceCache _cache;
        private readonly IVisitorGroupRepository _vgStore;
        private const string CacheableVisitorGroupsCacheKey = "Eri:CacheableVisitorGroupsCache";
        private static readonly object CacheLock = new object();

        public CacheableVisitorGroupRepository()
              : this(ServiceLocator.Current.GetInstance<IVisitorGroupRepository>(), ServiceLocator.Current.GetInstance<IVisitorGroupEvents>(), 
                    ServiceLocator.Current.GetInstance<ISynchronizedObjectInstanceCache>())
        {
        }

        public CacheableVisitorGroupRepository(IVisitorGroupRepository visitorGroupRepository, IVisitorGroupEvents visitorGroupEvents, 
            ISynchronizedObjectInstanceCache cache)
        {
            _vgStore = visitorGroupRepository;
            _cache = cache;

            visitorGroupEvents.SavedVisitorGroup += ClearCache;
            visitorGroupEvents.DeletedVisitorGroup += ClearCache;
        }

        /// <summary>
        /// Return Id of all visitor group which is Akamai cacheable
        /// </summary>
        public IEnumerable<Guid> GetCacheableVisitorGroupIds()
        {
            var vgs = _cache.Get(CacheableVisitorGroupsCacheKey) as List<Guid>;

            if (vgs == null) {
                lock (CacheLock)
                {
                    vgs = _cache.Get(CacheableVisitorGroupsCacheKey) as List<Guid>;
                    if (vgs != null)
                        return vgs;
                    
                    // If visitor group only contains Akamai Cacheable criterions then it is cacheable.
                    vgs = _vgStore.List().Where(v => v.Criteria.All(c => 
                            {
                                var type = Type.GetType(c.TypeName);
                                return type != null
                                    && type.GetInterfaces().Any(t => t == typeof(ICdnCacheable));
                            }))
                        .Select(v => v.Id).ToList();

                    _cache.Insert(CacheableVisitorGroupsCacheKey, vgs, null);
                }
            }
            
            return vgs;
        }

        private void ClearCache(object sender, VisitorGroupEventArgs args)
        {
            _cache.Remove(CacheableVisitorGroupsCacheKey);
        }
    }
}