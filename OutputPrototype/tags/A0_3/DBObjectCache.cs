using System;
using Cybertivity.CacheLib;

namespace Teletrack.Common.DataLayer {
	/// <summary>
	/// DBObjectCache is a wrapper around a Cybertivity.CacheLib.ObjectCache
	/// It's sole purpose is to restrict access to some methods and properties
	/// of the underlying Teletrack.Common.DataLayer.ObjectCache
	/// </summary>
	public class DBObjectCache {
		private ObjectCache _localCache = null;

		public DBObjectCache(bool usePopularCaching) {
			_localCache = new ObjectCache(usePopularCaching);
		}

		#region Properties

		/// <summary>
		/// Returns the number of objects currently in the cache for this class
		/// </summary>
		public long Count {
			get {
				return _localCache.Count;
			}
		}

		/// <summary>
		/// Returns the number of queries for all cached 
		/// classes, i.e. - everything queried
		/// </summary>
		public long NumQueriesTotal {
			get {
				return _localCache.NumQueriesTotal;
			}
		}

		/// <summary>
		/// Returns the number of queries for this clases cache
		/// </summary>
		public long NumQueries {
			get {
				return _localCache.NumQueries;
			}
		}

		/// <summary>
		/// Returns the number of cached items for all classes
		/// </summary>
		public long CountTotal {
			get {
				return _localCache.CountTotal;
			}
		}

		/// <summary>
		/// Returns the total number of Cache Hits for all cached classes
		/// </summary>
		public static long NumberCacheHitsTotal {
			get {
				return ObjectCache.NumberCacheHitsTotal;
			}
		}

		/// <summary>
		/// Returns the number of Cache hits for this class
		/// </summary>
		public long 	NumberCacheHits {
			get {
				return _localCache.NumberCacheHits;
			}
		}


		/// <summary>
		/// If true, the items in this cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>

		//TODO: Should the popular caching consider number of queries for all time or just 
		//those within the UnusedThreshold limit (or MaxLife limit) ?!?

		protected internal bool UsePopularCaching {
			get {
				return _localCache.UsePopularCaching;
			}
			set {
				_localCache.UsePopularCaching = value;
			}
		}

		/// <summary>
		/// No objects will be added to the cache and no queries performed unless this 
		/// is true.  It does not clear the cached data, but items in the cache may go 
		/// stale if it is left disabled longer than the unusedThreshold value.
		/// Also, items may be removed if they are older than the MaxLife setting
		/// </summary>
		protected internal bool Enabled {
			get {
				return _localCache.Enabled;
			}
			set {
				_localCache.Enabled = value;
			}
		}

		/// <summary>
		/// The number of minutes an item will remain in cache without any requests 
		/// for it. Set to 0 for unlimited.  This should be less than MaxLife for it
		/// to be effective (unless maxlife is 0).
		/// </summary>
		protected internal int UnusedThreshold {
			get {
				return _localCache.UnusedThreshold;
			}
			set {
				_localCache.UnusedThreshold = value;
			}
		}

		/// <summary>
		/// The number of minutes an item will remain in cache regardless of all other 
		/// factors.  Set to zero to disable this behaviour. This should be more than 
		/// the UnusedThreshold or else UnusedThreshold will be uneffective.
		/// </summary>
		protected internal int MaxLife {
			get {
				return _localCache.MaxLife;
			}
			set {
				_localCache.MaxLife = value;
			}
		}

		protected internal int MaxItems {
			get {
				return _localCache.MaxItems;
			}
			set {
				_localCache.MaxItems = value;
			}
		}


		#endregion Properties

		#region Methods


		/// <summary>
		/// If caching is enabled, returns an object from the cache that matches the key if 
		/// one is found.  If none is found, null is returned.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public object QueryCache(object key) {	
			return _localCache.queryCache(Convert.ToString(key));
		}
		
		/// <summary>
		/// Tries to add an item to the cache.  The item may or may not actually be added 
		/// depending on how many times it has been sent to the cache, whether the 
		/// usePopularCaching is enabled, etc
		/// </summary>
		/// <param name="key"></param>
		/// <param name="obj"></param>
		/// <returns>int indicating whether it was added to the cache</returns>
		protected internal int cache(object key, ICachedObject obj) {
			return _localCache.cache(key,obj);
		}

		/// <summary>
		/// Resets the number of queries for a particular key to zero
		/// </summary>
		/// <param name="key"></param>
		protected internal void resetCacheQueryCount(object key){
			_localCache.resetCacheQueryCount(key);
		}

		/// <summary>
		/// Returns the number of queries for a specified key.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public int findNumberOfQueries(object key){
			return _localCache.findNumberOfQueries(key);
		}

		/// <summary>
		/// Clears all cached objects and the number of queries per object.
		/// The total number of hits is NOT reset.
		/// </summary>
		protected internal void flush(){
			_localCache.flush(true,false);
		}

		/// <summary>
		/// Clears all cached objects.
		/// </summary>
		/// <param name="resetQueryCounts">Whether to reset the number of queries per object</param>
		/// <param name="resetNumCacheHits">Whether to reset the total number of hits to zero.</param>
		protected internal void flush(bool resetQueryCounts, bool resetNumCacheHits){
			_localCache.flush(resetQueryCounts, resetNumCacheHits);
		}


		/// <summary>
		/// Removes an object specified by the key provided from the cache
		/// </summary>
		/// <param name="key"></param>
		protected internal void removeFromCache(object key){
			_localCache.removeFromCache(key);

		}
		#endregion Methods
	}
}
