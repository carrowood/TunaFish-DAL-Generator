using System;
using System.Collections;

namespace Cybertivity.CacheLib {
	/// <summary>
	/// This class maintains a collection of caches, one cache for each 
	/// classtype.  It is not used in the CacheLib itself but is present 
	/// for code using the CacheLib.
	/// 
	/// For metrics (WMI) to work, you must use this class and NOT use the
	/// ObjectCache directly.
	/// </summary>
	public class CacheManager {
		private static CacheManager instance = null;
		private static Hashtable caches = new Hashtable();

		/// <summary>
		/// Singleton patteren;
		/// </summary>
		private CacheManager() {

		}

		/// <summary>
		/// Singleton patteren; may not be thread safe!
		/// </summary>
		/// <returns>An instance of the CacheManager;  If one already exists it is returned instead of creating a new one.</returns>
		public static CacheManager GetInstance(){
			if(instance==null){
				return new CacheManager();
			}else{
				return instance;
			}
		}

		internal ObjectCache GetCache(string cacheName){
			return GetClassCache(cacheName);
		}

		/// <summary>
		/// Adds the current instance of this string cacheNameect to the appropriate cache
		///	The item may or may not actually be added depending on how many times it has 
		///	been sent to the cache, whether the UsePopularCaching is enabled, etc 
		/// </summary>
		/// <param name="cacheName">Name of the cache to use</param>
		/// <param name="obj">A unique identifer for this object;  If this is from a 
		/// database, the primary key would be a great choice.</param>
		/// <returns>An integer that matches either:
		///			ObjectCache.ADDED_TO_CACHE_OK
		///			ObjectCache.ADDED_TO_CACHE_FAILED
		///			ObjectCache.ALREADY_IN_CACHE
		///	</returns>
		public CacheResultCode Cache(string cacheName, ICachedObject obj){
			ObjectCache objCache = GetClassCache(cacheName);
			CacheResultCode result = objCache.Cache(obj.GetCacheKey(), obj);
			if(result==CacheResultCode.ADDED_TO_CACHE_OK){
				//				CounterManager.IncrementNumberCached(obj.GetType());
			}else if(result==CacheResultCode.ADDED_TO_CACHE_FAIL){
				//				CounterManager.IncrementNumberRequestsDeclined(obj.GetType());
			}else if(result==CacheResultCode.ALREADY_IN_CACHE){
				//				CounterManager.IncrementNumberUpdates(obj.GetType());
			}
			return result;
		}

		/// <summary>
		/// Adds an object to the cache.
		/// </summary>
		/// <param name="cacheName">The name of the cache to add to</param>
		/// <param name="key">A unique identifier for this object.</param>
		/// <param name="cachedObject">The object to cache</param>
		/// <returns>A result code of type CacheResultCode that identifies success or failure</returns>
		public CacheResultCode Cache(string cacheName, object key, ICachedObject cachedObject){
			ObjectCache objCache = GetClassCache(cacheName);
			CacheResultCode result = objCache.Cache(key, cachedObject);
			if(result==CacheResultCode.ADDED_TO_CACHE_OK){
				//				CounterManager.IncrementNumberCached(obj.GetType());
			}else if(result==CacheResultCode.ADDED_TO_CACHE_FAIL){
				//				CounterManager.IncrementNumberRequestsDeclined(obj.GetType());
			}else if(result==CacheResultCode.ALREADY_IN_CACHE){
				//				CounterManager.IncrementNumberUpdates(obj.GetType());
			}
			return result;
		}

		/// <summary>
		/// Returns the appropriate cache for this ICachedObject.  If one does not exist
		/// it is created (using the cache name as a key in the collection of
		/// caches) and returned.
		/// </summary>
		/// <param name="cacheName">The name of the Cache</param>
		private ObjectCache GetClassCache(string cacheName){
			ObjectCache objCache = (ObjectCache) caches[cacheName];
			if(objCache==null){
				objCache = new ObjectCache(cacheName);
				caches.Add(cacheName,objCache);
				//				CounterManager.IncrementTotalCacheInstances();
			}
			return objCache;
		}

		/// <summary>
		/// Clears all cached objects from the appropriate cache.
		/// </summary>
		/// <param name="cacheName">Name of the cache to use</param>
		/// <param name="resetQueryCounts">Whether to reset the number of queries per object</param>
		/// <param name="resetNumCacheHits">Whether to reset the total number of hits to zero.</param>
		public void FlushCache(string cacheName, bool resetQueryCounts, bool resetNumCacheHits){
			ObjectCache objCache = GetClassCache(cacheName);
			objCache.Flush(resetQueryCounts,resetNumCacheHits);
			//			CounterManager.IncrementNumberFlushes(obj.GetType());
		}

		/// <summary>
		/// Clears all cached objects and the number of queries per object
		/// from the appropriate cache.
		/// The total number of hits is NOT reset.
		/// </summary>
		public void FlushCache(string cacheName){
			ObjectCache objCache = GetClassCache(cacheName);
			objCache.Flush();
			//			CounterManager.IncrementNumberFlushes(obj.GetType());
		}

		/// <summary>
		/// Tries to retrieve the ICachedObject with the specified key from 
		/// the appropriate cache.  If it is not found a null will be returned 
		/// </summary>
		/// <param name="cacheName">Name of the cache to use</param>
		/// <param name="key">A unique identifier for the object to be cached</param>
		/// <returns></returns>
		public ICachedObject QueryCache(string cacheName, object key){	
			ObjectCache objCache = GetClassCache(cacheName);

			//			if(objCache.CacheConfig.Enabled) CounterManager.IncrementNumberQueries(obj.GetType());
			bool isHit = false;  
			ICachedObject objReturned = (ICachedObject) objCache.QueryCache(key, out isHit);

			if(isHit){
				//				CounterManager.IncrementNumberHits(obj.GetType());
			}else{
				//				CounterManager.IncrementNumberMisses(obj.GetType());
			}

			return objReturned;
		}

		
		/// <summary>
		/// Returns the number of queries against the appropriate cache 
		/// for the specified key
		/// </summary>
		/// <param name="cacheName">Name of the cache to use</param>
		/// <param name="key">A unique identifier for the object to be cached</param>
		/// <returns>The number of queries for a specified key</returns>
		public long FindNumberOfCacheQueries(string cacheName, object key){
			ObjectCache objCache = GetClassCache(cacheName);
			return objCache.FindNumberOfQueries(key);
		}


		/// <summary>
		/// Returns the number of queries for all instances of the ObjectCache 
		/// class, i.e. - everything queried across all caches
		/// </summary>
		public long NumQueriesTotal( ) {
			return CacheStatistics.NumQueriesTotal;
		}

		/// <summary>
		/// Removes the ICachedObject specified by the key provided from the appropriate cache
		/// </summary>
		/// <param name="cacheName">Name of the cache to use</param>
		/// <param name="key">A unique identifier for the object to be cached</param>
		public void RemoveFromCache(string cacheName, object key){
			ObjectCache objCache = GetClassCache(cacheName);
			CacheResultCode result = objCache.RemoveFromCache( key);
			if(result==CacheResultCode.REMOVE_SUCCESS){
				//				CounterManager.IncrementNumberRemovals(obj.GetType());
			}
		}

		/// <summary>
		/// Removes this instance of an ICachedObject from the appropriate cache
		/// </summary>
		public void RemoveFromCache(string cacheName, ICachedObject obj){
			ObjectCache objCache = GetClassCache(cacheName);
			CacheResultCode result = objCache.RemoveFromCache(obj.GetCacheKey());
			if(result==CacheResultCode.REMOVE_SUCCESS){
				//				CounterManager.IncrementNumberRemovals(obj.GetType());
			}
		}

		/// <summary>
		/// Returns the number of queries for a this instance of a ICachedObject.
		/// </summary>
		public long CacheTimesQueried(string cacheName, object key) {
			ObjectCache objCache = GetClassCache(cacheName);
			return objCache.FindNumberOfQueries(key);
		}

		/// <summary>
		/// Returns the cache configuration for this object 
		/// </summary>
		public CacheConfig GetCacheConfig(string cacheName){
			ObjectCache objCache = GetClassCache(cacheName);
			return  objCache.CacheConfig; 
		}

		/// <summary>
		/// Returns the cache statistics for this object 
		/// </summary>
		public CacheStatistics GetCacheStatistics(string cacheName){
			ObjectCache objCache = GetClassCache(cacheName);
			return  objCache.CacheStatistics; 
		}

		/// <summary>
		/// Deconstructor.  Same as Dispose() except that it calls the vase dispose for you.
		/// </summary>
		~CacheManager(){
			//			CounterManager.CleanUpCategories();
		}

	}
}


