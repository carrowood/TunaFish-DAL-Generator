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

		internal ObjectCache GetCache(ICachedObject cacheType){
			return GetClassCache(cacheType);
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
		public CacheResultCode Cache(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			CacheResultCode result = objCache.Cache(obj.GetCacheKey(), obj);
			if(result==CacheResultCode.ADDED_TO_CACHE_OK){
				CounterManager.IncrementNumberCached(obj.GetType().Name.ToString());
			}else if(result==CacheResultCode.ADDED_TO_CACHE_FAIL){
				CounterManager.IncrementNumberRequestsDeclined(obj.GetType().Name.ToString());
			}else if(result==CacheResultCode.ALREADY_IN_CACHE){
				CounterManager.IncrementNumberUpdates(obj.GetType().Name.ToString());
			}
			return result;
		}

		public CacheResultCode Cache(object key, ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			CacheResultCode result = objCache.Cache(key, obj);
			if(result==CacheResultCode.ADDED_TO_CACHE_OK){
				CounterManager.IncrementNumberCached(obj.GetType().Name.ToString());
			}else if(result==CacheResultCode.ADDED_TO_CACHE_FAIL){
				CounterManager.IncrementNumberRequestsDeclined(obj.GetType().Name.ToString());
			}else if(result==CacheResultCode.ALREADY_IN_CACHE){
				CounterManager.IncrementNumberUpdates(obj.GetType().Name.ToString());
			}
			return result;
		}

		/// <summary>
		/// Returns the appropriate cache for this ICachedObject.  If one does not exist
		/// it is created (using the ICachedObject GetObjectType as a key in the collection of
		/// caches) and returned.
		/// </summary>
		/// <param name="obj"></param>
		private ObjectCache GetClassCache(ICachedObject obj){
			ObjectCache objCache = (ObjectCache) caches[obj.GetCacheObjectType()];
			if(objCache==null){
				objCache = new ObjectCache();
				caches.Add(obj.GetCacheObjectType(),objCache);
				CounterManager.IncrementTotalCacheInstances();
			}
			return objCache;
		}

		public CacheMetrics GetMetrics(ICachedObject obj){
			ObjectCache objCache = (ObjectCache) caches[obj.GetCacheObjectType()];
			return new CacheMetrics(objCache);
		}

		/// <summary>
		/// Clears all cached objects from the appropriate cache.
		/// </summary>
		/// <param name="resetQueryCounts">Whether to reset the number of queries per object</param>
		/// <param name="resetNumCacheHits">Whether to reset the total number of hits to zero.</param>
		public void FlushCache(ICachedObject obj, bool resetQueryCounts, bool resetNumCacheHits){
			ObjectCache objCache = GetClassCache(obj);
			objCache.Flush(resetQueryCounts,resetNumCacheHits);
			CounterManager.IncrementNumberFlushes(obj.GetType().Name.ToString());
		}

		/// <summary>
		/// Clears all cached objects and the number of queries per object
		/// from the appropriate cache.
		/// The total number of hits is NOT reset.
		/// </summary>
		public void FlushCache(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			objCache.Flush();
			CounterManager.IncrementNumberFlushes(obj.GetType().Name.ToString());
		}

		/// <summary>
		/// Tries to retrieve the ICachedObject with the specified key from 
		/// the appropriate cache.  If it is not found a null will be returned 
		/// </summary>
		/// <param name="scoredLoan"></param>
		/// <param name="connectionString"></param>
		/// <returns></returns>
		public ICachedObject QueryCache(ICachedObject obj, object key){	
			ObjectCache objCache = GetClassCache(obj);

			if(objCache.Enabled) CounterManager.IncrementNumberQueries(obj.GetType().Name.ToString());
			bool isHit = false;  
			ICachedObject objReturned = (ICachedObject) objCache.QueryCache(key, out isHit);

			if(isHit){
				CounterManager.IncrementNumberHits(obj.GetType().Name.ToString());
			}else{
				CounterManager.IncrementNumberMisses(obj.GetType().Name.ToString());
			}

			return objReturned;
		}

		
		/// <summary>
		/// Returns the number of queries against the appropriate cache 
		/// for the specified key
		/// </summary>
		/// <param name="int"></param>
		/// <returns></returns>
		public long FindNumberOfCacheQueries(ICachedObject obj, object key){
			ObjectCache objCache = GetClassCache(obj);
			return objCache.FindNumberOfQueries(key);
		}


		/// <summary>
		/// Returns the number of queries for all instances of the ObjectCache 
		/// class, i.e. - everything queried across all caches
		/// </summary>
		public long NumQueriesTotal(ICachedObject obj) {
			ObjectCache objCache = GetClassCache(obj);
			return objCache.NumQueriesTotal;
		}

		/// <summary>
		/// Removes the ICachedObject specified by the key provided from the appropriate cache
		/// </summary>
		/// <param name="int"></param>
		public void RemoveFromCache(ICachedObject obj, object key){
			ObjectCache objCache = GetClassCache(obj);
			CacheResultCode result = objCache.RemoveFromCache( key);
			if(result==CacheResultCode.REMOVE_SUCCESS){
				CounterManager.IncrementNumberRemovals(obj.GetType().Name.ToString());
			}
		}

		/// <summary>
		/// Removes this instance of an ICachedObject from the appropriate cache
		/// </summary>
		public void RemoveFromCache(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			CacheResultCode result = objCache.RemoveFromCache(obj.GetCacheKey());
			if(result==CacheResultCode.REMOVE_SUCCESS){
				CounterManager.IncrementNumberRemovals(obj.GetType().Name.ToString());
			}
	}

		/// <summary>
		/// Returns the number of queries for a this instance of a ICachedObject.
		/// </summary>
		public long CacheTimesQueried(ICachedObject obj, object key) {
			ObjectCache objCache = GetClassCache(obj);
			return objCache.FindNumberOfQueries(key);
		}

		/// <summary>
		/// Specifies whether or not caching is enabled for the appropriate cache
		/// </summary>
		public void SetEnabled(ICachedObject obj, bool enabled)  {
			ObjectCache objCache = GetClassCache(obj);
			objCache.Enabled = enabled;
		}

		/// <summary>
		/// Returns whether or not caching is enabled for the appropriate cache
		/// </summary>
		/// <param name="obj"></param>
		/// <param name="enabled"></param>
		/// <returns></returns>
		public bool GetEnabled(ICachedObject obj)  {
			ObjectCache objCache = GetClassCache(obj);
			return objCache.Enabled;
		}

		/// <summary>
		//// The number of minutes an item will remain in the appropriate cache without 
		//// any requests for it. 
		/// </summary>
		public int GetUnusedThreshold(ICachedObject obj) {
			ObjectCache objCache = GetClassCache(obj);
			return objCache.UnusedThreshold;
		}

		/// <summary>
		//// The maximum number of minutes an item will remain in the appropriate cache 
		//// regardless of all other factors. Set to 0 for unlimited.
		/// </summary>
		public int GetMaxLife(ICachedObject obj) {
			ObjectCache objCache = GetClassCache(obj);
			return objCache.MaxLife;
		}


		/// <summary>
		//// The number of minutes an item will remain in the appropriate cache without 
		//// any requests for it. Set to 0 for unlimited.
		/// </summary>
		public void SetUnusedThreshold(ICachedObject obj, int minutes) {
			ObjectCache objCache = GetClassCache(obj);
			objCache.UnusedThreshold=minutes;
		}

		/// <summary>
		//// The maximum number of minutes an item will remain in the appropriate cache 
		//// regardless of all other factors. Set to 0 for unlimited.
		/// </summary>
		public void SetMaxLife(ICachedObject obj, int minutes) {
			ObjectCache objCache = GetClassCache(obj);
			objCache.MaxLife=minutes;
		}

		/// <summary>
		/// Returns the number of instances of this class currently in the appropriate 
		/// cache belonging to this class
		/// </summary>
		public long GetCount(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			return objCache.Count; 
		}
		
		/// <summary>
		/// Returns the number of instances of ALL classes currently in all caches
		/// </summary>
		public long GetCountAll(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			return objCache.CountTotal; 
		}

		/// <summary>
		/// If true, the items in the appropriate cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>
		public bool GetUsePopularCaching(ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			return objCache.UsePopularCaching; 
		}

		/// <summary>
		/// If true, the items in the appropriate cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>
		public void SetUsePopularCaching(ICachedObject obj, bool usePopularCaching){
			ObjectCache objCache = GetClassCache(obj);
			objCache.UsePopularCaching = usePopularCaching; 
		}

		/// <summary>
		/// The maximum number of items to cache. 0 is unlimited. 
		/// </summary>
		public int GetMaxItems (ICachedObject obj){
			ObjectCache objCache = GetClassCache(obj);
			return objCache.MaxItems; 
		}

		/// <summary>
		/// The maximum number of items to cache. 0 is unlimited.  If unlimited, 
		/// then "Popular Caching" is disabled since it makes no sense.  Also, if you
		/// are lowering this value and the queue is full, some items will be removed from 
		/// the queue.  Which items are removed depends on the "usePopualrCaching" setting.
		/// </summary>
		public void SetMaxItems (ICachedObject obj, int maxItems){
			ObjectCache objCache = GetClassCache(obj);
			objCache.MaxItems = maxItems;
		}

		/// <summary>
		/// Deconstructor.  Same as Dispose() excepth that it calls the vase dispose for you.
		/// </summary>
		~CacheManager(){
			CounterManager.CleanUpCategories();
		}

	}
}


