/* eslint-disable @typescript-eslint/no-explicit-any */
type GlobalCacheObject = {
    expiredToTimeStamp: number;
    value: any;
    key: string;
}
export class MemoryCacheHelper {
    static _globalCache: Record<string, GlobalCacheObject> = {}
    static setCache(key: string, value: any, ttlInMilliseconds: number) {
        MemoryCacheHelper._globalCache[key] = {
            expiredToTimeStamp: Date.now() + ttlInMilliseconds,
            key: key,
            value: value,
        } as GlobalCacheObject;
    }

    static removeCache(key: string) {
        delete MemoryCacheHelper._globalCache[key];
    }
    static removeCachesPrefix(prefixKey: string) {
        const validKeys = Object.keys(MemoryCacheHelper._globalCache).filter(s => s.startsWith(prefixKey));
        for (const key of validKeys) {
            MemoryCacheHelper.removeCache(key)
        }
    }
    static getCache<T = any>(key: string) {
        const contentCache = MemoryCacheHelper._globalCache[key];
        if (!contentCache?.value) {
            return undefined;
        }
        if (contentCache.expiredToTimeStamp < Date.now()) {
            MemoryCacheHelper.removeCache(key);
            return undefined;
        }

        return contentCache.value as T;
    }
    static getOrSetCache<T = any>(key: string, cacheCreator: () => T, ttlInMilliseconds: number) {
        let cacheValue = MemoryCacheHelper.getCache(key);
        if (cacheValue) {
            return cacheValue;
        }
        cacheValue = cacheCreator();
        MemoryCacheHelper.setCache(key, cacheValue, ttlInMilliseconds);

        return cacheValue;
    }

}
