using System;

namespace Cybertivity.CacheLib
{
	/// <summary>
	/// Statistics for a cache (ObjectCache class)
	/// </summary>
	[Serializable]
	public class CacheStatistics
	{
		#region Members
		private long _numQueries = 0;
		private static long _numQueriesTotal = 0;
		private long _count = 0;
		private static long _countTotal = 0;
		private long _numberCacheHits = 0;
		private static long _numberCacheHitsTotal = 0;
		#endregion Members

		internal CacheStatistics() {
		}

		#region Methods

		internal void ResetNumberCacheHits(){
			_numberCacheHits = 0;
		}

		internal void IncrementNumCacheHits(){
			_numberCacheHits ++;
			_numberCacheHitsTotal ++;
		}

		internal void IncrementNumQueries(){
			_count ++;
			_countTotal ++;
		}

		internal void IncrementCount( ){
			_count ++;
			_countTotal ++;
		}

		internal void DecrementCountBy(long num ){
			_count -= num;
			_countTotal -= num;
		}
		#endregion Methods

		#region Properties
		/// <summary>
		/// Returns the number of objects currently in the cache
		/// </summary>
		public long Count {
			get {
				return _count;
			}
		}

		/// <summary>
		/// Returns the number of queries for all instances of the ObjectCache 
		/// class, i.e. - everything queried
		/// </summary>
		public static long NumQueriesTotal {
			get {
				return _numQueriesTotal;
			}
		}

		/// <summary>
		/// Returns the number of queries for this instances of the ObjectCache class
		/// </summary>
		public long NumQueries {
			get {
				return _numQueries;
			}
		}

		/// <summary>
		/// Returns the number of items cached across all instance of the ObjectCache class
		/// </summary>
		public static long CountTotal {
			get {
				return _countTotal;
			}
		}


		/// <summary>
		/// Returns the number of Cache hits for this instance of the ObjectManager class
		/// </summary>
		public long NumberCacheHits {
			get {
				return _numberCacheHits;
			}
		}

		/// <summary>
		/// Returns the total number of Cache Hits for all instances of the ObjectCache class
		/// </summary>
		public static long 	NumberCacheHitsTotal {
			get {
				return _numberCacheHitsTotal;
			}
		}

		#endregion Properties
	}
}
