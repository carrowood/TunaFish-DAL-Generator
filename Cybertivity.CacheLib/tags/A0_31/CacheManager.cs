using System;
using System.Collections;

namespace Cybertivity.CacheLib {
	/// <summary>
	/// This class maintains a collection of caches, one cache for each classtype.
	/// </summary>
	public class CacheManager {
		private static CacheManager instance = null;
		private static Hashtable caches = new Hashtable();

		/// <summary>
		/// Singleton patteren; may not be thread safe!
		/// </summary>
		private CacheManager() {

		}

		/// <summary>
		/// Singleton patteren; may not be thread safe!
		/// </summary>
		/// <returns>An instance of the CacheManager;  If one already exists it is returned instead of creating a new one.</returns>
		public static CacheManager getCacheManager(){
			if(instance==null){
				return new CacheManager();
			}else{
				return instance;
			}
		}

		/// <summary>
		/// Adds the current instance of this ICachedObject object to the appropriate cache
		///	The item may or may not actually be added depending on how many times it has 
		///	been sent to the cache, whether the UsePopularCaching is enabled, etc 
		/// </summary>
		/// <param name="obj">A unique identifer for this object;  If this is from a 
		/// database, the primary key would be a great choice.</param>
		/// <returns>An integer that matches either:
		///			ObjectCache.ADDED_TO_CACHE_OK
		///			ObjectCache.ADDED_TO_CACHE_FAILED
		///			ObjectCache.ALREADY_IN_CACHE
		///	</returns>
		public int cache(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			return objCache.cache(obj.getCacheKey(), obj);
		}

		/// <summary>
		/// Returns the appropriate cache for this ICachedObject.  If one does not exist
		/// it is created (using the ICachedObject getCacheObjectType as a key in the collection of
		/// caches) and returned.
		/// </summary>
		/// <param name="obj"></param>
		private ObjectCache getCache(ICachedObject obj){
			ObjectCache objCache = (ObjectCache) caches[obj.getCacheObjectType()];
			if(objCache==null){
				objCache = new ObjectCache();
				caches.Add(obj.getCacheObjectType(),objCache);
			}
			return objCache;
		}

		/// <summary>
		/// Clears all cached objects from the appropriate cache.
		/// </summary>
		/// <param name="resetQueryCounts">Whether to reset the number of queries per object</param>
		/// <param name="resetNumCacheHits">Whether to reset the total number of hits to zero.</param>
		public void flushCache(ICachedObject obj, bool resetQueryCounts, bool resetNumCacheHits){
			ObjectCache objCache = getCache(obj);
			objCache.flush(resetQueryCounts,resetNumCacheHits);
		}

		/// <summary>
		/// Clears all cached objects and the number of queries per object
		/// from the appropriate cache.
		/// The total number of hits is NOT reset.
		/// </summary>
		public void flushCache(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			objCache.flush();
		}

		/// <summary>
		/// Tries to retrieve the ICachedObject with the specified key from 
		/// the appropriate cache.  If it is not found a null will be returned 
		/// </summary>
		/// <param name="scoredLoan"></param>
		/// <param name="connectionString"></param>
		/// <returns></returns>
		public ICachedObject queryCache(ICachedObject obj, object key){
			ObjectCache objCache = getCache(obj);
			return (ICachedObject) objCache.queryCache(key);
		}

		
		/// <summary>
		/// Returns the number of queries against the appropriate cache 
		/// for the specified key
		/// </summary>
		/// <param name="int"></param>
		/// <returns></returns>
		public long findNumberOfCacheQueries(ICachedObject obj, object key){
			ObjectCache objCache = getCache(obj);
			return objCache.findNumberOfQueries(key);
		}


		/// <summary>
		/// Returns the number of queries for all instances of the ObjectCache 
		/// class, i.e. - everything queried across all caches
		/// </summary>
		public long NumQueriesTotal(ICachedObject obj) {
			ObjectCache objCache = getCache(obj);
			return objCache.NumQueriesTotal;
		}

		/// <summary>
		/// Removes the ICachedObject specified by the key provided from the appropriate cache
		/// </summary>
		/// <param name="int"></param>
		public void removeFromCache(ICachedObject obj, object key){
			ObjectCache objCache = getCache(obj);
			objCache.removeFromCache( key);
		}

		/// <summary>
		/// Removes this instance of an ICachedObject from the appropriate cache
		/// </summary>
		public void removeFromCache(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			objCache.removeFromCache(obj.getCacheKey());
		}

		/// <summary>
		/// Returns the number of queries for a this instance of a ICachedObject.
		/// </summary>
		public long cacheTimesQueried(ICachedObject obj, object key) {
			ObjectCache objCache = getCache(obj);
			return objCache.findNumberOfQueries(key);
		}

		/// <summary>
		/// Specifies whether or not caching is enabled for the appropriate cache
		/// </summary>
		public void setEnableCaching(ICachedObject obj, bool enabled)  {
			ObjectCache objCache = getCache(obj);
			objCache.Enabled = enabled;
		}

		/// <summary>
		/// Returns whether or not caching is enabled for the appropriate cache
		/// </summary>
		/// <param name="obj"></param>
		/// <param name="enabled"></param>
		/// <returns></returns>
		public bool getEnableCaching(ICachedObject obj, bool enabled)  {
			ObjectCache objCache = getCache(obj);
			return objCache.Enabled;
		}

		/// <summary>
		//// The number of minutes an item will remain in the appropriate cache without 
		//// any requests for it. 
		/// </summary>
		public int getCacheUnusedThreshold(ICachedObject obj) {
			ObjectCache objCache = getCache(obj);
			return objCache.UnusedThreshold;
		}

		/// <summary>
		//// The number of minutes an item will remain in the appropriate cache without 
		//// any requests for it. Set to 0 for unlimited.
		/// </summary>
		public void setCacheUnusedThreshold(ICachedObject obj, int minutes) {
			ObjectCache objCache = getCache(obj);
			objCache.UnusedThreshold=minutes;
		}

		/// <summary>
		/// Returns the number of instances of this class currently in the appropriate 
		/// cache belonging to this class
		/// </summary>
		public long getCacheCount(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			return objCache.Count; 
		}
		
		/// <summary>
		/// Returns the number of instances of ALL classes currently in all caches
		/// </summary>
		public long getCacheCountAll(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			return objCache.CountTotal; 
		}

		/// <summary>
		/// If true, the items in the appropriate cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>
		public bool getCacheUsePopularCaching(ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			return objCache.UsePopularCaching; 
		}

		/// <summary>
		/// If true, the items in the appropriate cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>
		public void setCacheUsePopularCaching(ICachedObject obj, bool usePopularCaching){
			ObjectCache objCache = getCache(obj);
			objCache.UsePopularCaching = usePopularCaching; 
		}

		/// <summary>
		/// The maximum number of items to cache. 0 is unlimited. 
		/// </summary>
		public int getCacheMaxItems (ICachedObject obj){
			ObjectCache objCache = getCache(obj);
			return objCache.MaxItems; 
		}

		/// <summary>
		/// The maximum number of items to cache. 0 is unlimited.  If unlimited, 
		/// then "Popular Caching" is disabled since it makes no sense.  Also, if you
		/// are lowering this value and the queue is full, some items will be removed from 
		/// the queue.  Which items are removed depends on the "usePopualrCaching" setting.
		/// </summary>
		public void setCacheMaxItems (ICachedObject obj, int maxItems){
			ObjectCache objCache = getCache(obj);
			objCache.MaxItems = maxItems;
		}
	}
}


