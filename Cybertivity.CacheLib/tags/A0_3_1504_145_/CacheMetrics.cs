using System;

namespace Cybertivity.CacheLib
{
	/// <summary>
	/// Summary description for CacheMetrics.
	/// </summary>
	public class CacheMetrics
	{
		private static CacheManager _cacheManager = CacheManager.GetInstance();
		private ObjectCache _cache = null;
/*
		public CacheMetrics(ICachedObject cacheType)
		{
			_cache = _cacheManager.GetCache(cacheType);
		}
*/

	  public CacheMetrics(ObjectCache objCache) {
		  _cache = objCache;
	  }

		#region Properties
		/// <summary>
		/// Returns the number of objects currently in the cache
		/// </summary>
		public long Count {
			get {
				return _cache.Count;
			}
		}

		/// <summary>
		/// Returns the number of queries for all instances of the ObjectCache 
		/// class, i.e. - everything queried
		/// </summary>
		public long NumQueriesTotal {
			get {
				return _cache.NumQueriesTotal;
			}
		}

		/// <summary>
		/// Returns the number of queries for this instances of the ObjectCache class
		/// </summary>
		public long NumQueries {
			get {
				return _cache.NumQueries;
			}
		}

		/// <summary>
		/// Returns the number of items cached across all instance of the ObjectCache class
		/// </summary>
		public long CountTotal {
			get {
				return _cache.CountTotal;
			}
		}


		/// <summary>
		/// Returns the number of Cache hits for this instance of the ObjectManager class
		/// </summary>
		public long NumberCacheHits {
			get {
				return _cache.NumberCacheHits;
			}
		}
		#endregion Properties
	}
}
