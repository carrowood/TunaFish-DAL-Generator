using System;
using System.Collections;

namespace Cybertivity.CacheLib
{

	public enum CacheResultCode{
		ADDED_TO_CACHE_OK,
		ADDED_TO_CACHE_FAIL,
		ALREADY_IN_CACHE,
		REMOVE_SUCCESS,
		NOT_IN_CACHE
	}

	/// <summary>
	/// Provides a loose caching system for objects that do not change often.
	//  This is intended to be a way to prevent us from recreating objects that depend
	/// on db lookups to populate their data, thus saving trips to the db.
	/// 
	/// For metrics (WMI) to work, you must use the CacheManager instead of using the
	/// ObjectCache directly.
	/// </summary>
	public class ObjectCache
	{
		#region Members
		private int _unusedThreshold = 5; //minutes
		private int _maxLife = 5;  //minutes
		private int _maxItems = 50;
		private bool _enabled = true;
		private bool _usePopularCaching = true;
		private Hashtable _cacheTable = new Hashtable(50);
		private Hashtable _lastQueryTimePerKey = new Hashtable(50);
		private Hashtable _lastHitTimePerKey = new Hashtable(50);
		private Hashtable _numQueriesPerKey = new Hashtable(50);
		private Hashtable _timeCached = new Hashtable(50);

		private CacheStatistics _statistics = new CacheStatistics();
		#endregion Members
		
		
		#region Constructors
//		/// <summary>
//		/// Creates a new ObjectCache
//		/// </summary>
//		/// <param name="unusedThreshold">The number of minutes an item will remain in 
//		/// cache without any requests for it. Set to 0 for unlimited.</param>
//		/// <param name="maxItemsArg">The maximum number of items to cache. Set 
//		/// to 0 for unlimited.</param>
//		/// <param name="enablePriorityCachingArg">If true, the items in this cache 
//		/// are the n most requested items over the last x minutes.  If false, then 
//		/// the items in the cache are simply the last n items requested that were 
//		/// not cached.</param>
//		public ObjectCache(int unusedThresholdArg, int maxItemsArg, bool usePopularCachingArg)
//		{
//			_unusedThreshold = unusedThresholdArg;
//			_maxItems = maxItemsArg;
//			_usePopularCaching = usePopularCachingArg;
//		}
//
//		/// <summary>
//		/// Constucts a new ObjectCache using default values for everything except whether
//		/// it uses Popular Caching
//		/// </summary>
//		/// <param name="usePopularCachingArg"></param>
//		public ObjectCache(bool usePopularCachingArg)
//		{
//			_usePopularCaching = usePopularCachingArg;
//		}

		/// <summary>
		/// Constucts a new ObjectCache using default values 		
		/// </summary>
		public ObjectCache( )
		{
		}

		#endregion Constructors

		#region Methods


		/// <summary>
		/// If caching is enabled, returns an object from the cache that matches the key if 
		/// one is found.  If none is found, null is returned.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public object QueryCache(object key, out bool isHit) {
			object obj = null;
			DateTime now = DateTime.Now;
			isHit=false;

			//if caching is not enabled, or invalid key
			if(!_enabled || key==null){
				return null;
			}			
			_statistics.IncrementNumQueries();				
						
			//clear old cache items before we do query
			RemoveUnusedObjects();
			RemoveExpiredObjects();
						
			if(_cacheTable.ContainsKey(key)==true){
				obj = _cacheTable[key];	
				_statistics.IncrementNumCacheHits();				
				_lastHitTimePerKey[key] = now;
				isHit=true;
			}			
			
			//update query up time value
			_lastQueryTimePerKey[key] = now;  //When setting this property, if the specified key already exists 
			//in the Hashtable, the value is replaced; otherwise, a new 
			//element is created. In contrast, the Add method does not modify 
			//existing elements.
			
			//update num look ups for this key
			if(_numQueriesPerKey[key] == null){
				_numQueriesPerKey[key] = 0;
			}else{
				int num = (int)_numQueriesPerKey[key];
				_numQueriesPerKey[key] = num +1; //num++ didnt work here
			}									
			return obj;
		}

		public object QueryCache(object key) {
			bool isHit = false; 
			return QueryCache(key, out isHit);
		}
		
		/// <summary>
		/// Removes any objects that have not been accessed in more 
		/// minutes than the allowed UnusedThreshold
		/// </summary>
		private void RemoveUnusedObjects(){
			if(UnusedThreshold==0) return;
			DateTime now = DateTime.Now;
			DateTime oldestTimeAllowed = now.AddMinutes(-1 * _unusedThreshold);
			IDictionaryEnumerator e = _timeCached.GetEnumerator();
			//ArrayList toRemove = new ArrayList(10);
			
			lock (e){
				while(e.MoveNext()) {
					Object obj = e.Key;
					DateTime cacheTimeOfObject = (DateTime) e.Value;
					if(cacheTimeOfObject.CompareTo(oldestTimeAllowed)<0   ){
						//unused, remove
						if(_cacheTable.ContainsKey(obj)==true){
							ICachedObject iObj = (ICachedObject) _cacheTable[obj];	
							CounterManager.IncrementNumberUnusedRemovals(iObj.GetCacheObjectType());
						}
						RemoveFromCache(obj);
						//toRemove.Add(obj);
					}
				}	
			}
			//now remove from the timeCached
			//foreach(Object obj in toRemove){
				//toRemove.Remove(obj);
			//}
		}		

		/// <summary>
		/// Removes any objects that are older than the allowed MaxLife
		/// </summary>
		private void RemoveExpiredObjects(){
			if(_maxLife==0) return;
			DateTime now = DateTime.Now;
			//ArrayList toRemove = new ArrayList(10);
			DateTime oldestTimeAllowed = now.AddMinutes(-1 * _maxLife);
			IDictionaryEnumerator e = _timeCached.GetEnumerator();
			lock (e){
				while(e.MoveNext()) {
					Object obj = e.Key;
					DateTime cacheTimeOfObject = (DateTime) e.Value;
					if(cacheTimeOfObject.CompareTo(oldestTimeAllowed)<0   ){
						//expired, remove
						RemoveFromCache(obj);
						ICachedObject iObj = (ICachedObject) obj;
						CounterManager.IncrementNumberMaxLifeRemovals(iObj.GetCacheObjectType());
						//toRemove.Add(obj);
					}
				}	
			}
			//now remove from the timeCached
			//foreach(Object obj in toRemove){
				//toRemove.Remove(obj);
			//}
		}


		
		/// <summary>
		/// Tries to add an item to the cache.  The item may or may not actually be added 
		/// depending on how many times it has been sent to the cache, whether the 
		/// usePopularCaching is enabled, etc
		/// </summary>
		/// <param name="key"></param>
		/// <param name="obj"></param>
		/// <returns>int indicating whether it was added to the cache</returns>
		public CacheResultCode Cache(object key, ICachedObject obj)
		{
			if (!_enabled) 
			{
				return CacheResultCode.ADDED_TO_CACHE_FAIL;
			}

			RemoveUnusedObjects();
			RemoveExpiredObjects();
			
			//is it already in the cache?
			if(_cacheTable.Contains(key))
			{
				//add or update time cached
				_timeCached[key] = DateTime.Now;  
				return CacheResultCode.ALREADY_IN_CACHE;
			}
			
			//if the cache is not full, add it
			if(_cacheTable.Count < _maxItems)
			{
				//add or update time cached
				_timeCached[key] = DateTime.Now; 
				//cache
				_cacheTable.Add(key,obj);
				_statistics.IncrementCount();
				return CacheResultCode.ADDED_TO_CACHE_OK;
			}
			
			//if usePopularCaching is enabled determine how many lookups have been 
			//performed for this object. If the this has more lookups than the least 
			//most popular item, add it and remove the least popular.  It sucks to not
			//be popular, huh?
			if(_usePopularCaching)
			{
				object keyToRemove = FindLeastPopularKeyInCache();
				if(keyToRemove==null){
					//indicates that the cacheTable is empty; should never happen because we checked above
					return CacheResultCode.ADDED_TO_CACHE_FAIL;
				}else{
					long popularityOfLeastPopularInCache =  FindNumberOfQueries(keyToRemove);
					long popularityOfThisKey = FindNumberOfQueries(key);
					if(	popularityOfLeastPopularInCache < popularityOfThisKey) {
						//this object is more popular than one in the cache
						RemoveFromCache(keyToRemove);
						return AddToCache(key,obj);
					} 
					else {
						//the cache is full of more popular objects 
						return CacheResultCode.ADDED_TO_CACHE_FAIL;
					}
				}
			}
			else
			{
				if(_maxItems==0) //unlimited
				{
					return AddToCache(key,obj);
				}
				else
				//No PopularCaching; Bump the oldest item in cache and add the new one
				{
					RemoveOldestItemFromCache();
					return AddToCache(key,obj);
				}
			}
		}

		private void RemoveOldestItemFromCache(){
			object oldestObjectCached = FindOldestObjectInCache();
			if(oldestObjectCached!=null){
				RemoveFromCache(oldestObjectCached);
			}
		}

		private void RemoveLeastPopularKeyFromCache(){
			object leastPopularObjectCached = FindLeastPopularKey();
			if(leastPopularObjectCached!=null){
				RemoveFromCache(leastPopularObjectCached);
			}
		}


		/// <summary>
		/// Resets the number of queries for a particular key to zero
		/// </summary>
		/// <param name="key"></param>
		public void ResetCacheQueryCount(object key){
			_numQueriesPerKey.Remove(key);
		}

		private CacheResultCode AddToCache(object key, object obj){
			//add or update time cached
			_timeCached[key] = DateTime.Now; 
			//cache
			_cacheTable.Add(key, obj);
			_statistics.IncrementCount();
			return CacheResultCode.ADDED_TO_CACHE_OK;
		}

		/// <summary>
		/// Finds the object that has been in the cache the longest (oldest)
		/// If the cache is empty, null is returned.
		/// </summary>
		/// <returns></returns>
		private object FindOldestObjectInCache(){
			if(_cacheTable.Count==0) {
				return null;
			}		

			bool first = true;
			object oldestKey = null;
			DateTime oldestDateTime = DateTime.Now;
			IDictionaryEnumerator e = _timeCached.GetEnumerator();	
			while(e.MoveNext()) {
				if(first) {
					oldestKey = e.Key;
					oldestDateTime = (DateTime) e.Value;
					first = false;
					continue;
				}
				if(((DateTime)e.Value).Ticks  > oldestDateTime.Ticks) {
					oldestKey = e.Key;
					oldestDateTime = (DateTime) e.Value;
				}
			}		
			return oldestKey;									  
		}

		/// <summary>
		/// This iterates all members of the cache and returns the leaset popular one.
		/// If the cache is empty, null is returned.
		/// </summary>
		/// <returns>Teh key to the least popular object in the cache</returns>
		private object FindLeastPopularKeyInCache(){
			if(_cacheTable.Count==0) {
				return null;
			}
			bool first = true;
			object leastPopularKey = null;
			int smallestPopularity = 0;
			IDictionaryEnumerator e = _cacheTable.GetEnumerator();
			while(e.MoveNext()) {
				if(first) {
					leastPopularKey = e.Key;
					smallestPopularity = FindNumberOfQueries(e.Key);
					first = false;
					continue;
				}
				if(FindNumberOfQueries(e.Key)  < smallestPopularity) {
					leastPopularKey = e.Key;
					smallestPopularity = FindNumberOfQueries(e.Key);
				}
			}		
			return leastPopularKey;									  
		}	

		/// <summary>
		/// Returns the number of queries for a specified key.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public int FindNumberOfQueries(object key){
			if(key==null){
				return 0;
			}
			int number = 0;
			if(_numQueriesPerKey.ContainsKey(key)){
				number = (int) _numQueriesPerKey[key];
			}
			
			return number;
		}

		/// <summary>
		/// Clears all cached objects and the number of queries per object.
		/// The total number of hits is NOT reset.
		/// </summary>
		public void Flush(){
			Flush(true,false);
		}

		/// <summary>
		/// Clears all cached objects.
		/// </summary>
		/// <param name="resetQueryCounts">Whether to reset the number of queries per object</param>
		/// <param name="resetNumCacheHits">Whether to reset the total number of hits to zero.</param>
		public void Flush(bool resetQueryCounts, bool resetNumCacheHits){
			int numRemoved = _cacheTable.Count;
			_statistics.DecrementCountBy(numRemoved);
			_cacheTable.Clear();
			_timeCached.Clear();		
			if(resetQueryCounts){
				_numQueriesPerKey.Clear();
			}
			if(resetNumCacheHits){
				_statistics.ResetNumberCacheHits();
			}
		}

		/// <summary>
		/// Iterates all objects ever queried and returns the least popular.  If there are several 
		/// with the same popularity then the first one found with a tying popularity is
		/// reutrned.  If the no objects have been queried is empty, null is returned.
		/// The object returned may NOT be a cached object, only a queried object.
		/// TODO: for ties I probably should reurn the oldest...
		/// TODO: Theres gotta be a better way to do this... (Sort keys)		
		/// </summary>
		/// <returns></returns>
		private object FindLeastPopularKey()
		{			
			if(_numQueriesPerKey.Count==0)
			{
				return null;
			}
			bool first = true;
			object leastPopularKey = null;
			long smallestPopularity = 0;
			IDictionaryEnumerator e = _numQueriesPerKey.GetEnumerator();
			while(e.MoveNext())
			{
				if(first)
				{
					leastPopularKey = e.Key;
					smallestPopularity = (long) e.Value;
					first = false;
					continue;
				}
				if((long)e.Value  < smallestPopularity)
				{
					leastPopularKey = e.Key;
					smallestPopularity = (long) e.Value;
				}
			}		
			return leastPopularKey;									  
		}


		/// <summary>
		/// Iterates all objects ever queried and returns the object that has 
		/// not been queried in the longest time.
		/// The object returned may NOT be a cached object, only a queried object.  
		/// If cache is empty NULL is returned
		/// </summary>
		/// <returns></returns>
		private object FindLeastRecentlyQueriedKey()
		{
			if(_cacheTable.Count==0)
			{
				return null;
			}
			bool first = true;
			object leastRecentlyQueried = null;
			DateTime oldestQueryTime = DateTime.Now;
			IDictionaryEnumerator e = _lastQueryTimePerKey.GetEnumerator();
			while(e.MoveNext())
			{
				if(first)
				{
					leastRecentlyQueried = e.Key;
					oldestQueryTime = (DateTime) e.Value;
					first = false;
					continue;
				}
				if( ((DateTime)e.Value).Ticks  > oldestQueryTime.Ticks)
				{
					//this item is older
					leastRecentlyQueried = e.Key;
					oldestQueryTime = (DateTime) e.Value;
				}
			}		
			return leastRecentlyQueried;									  
		}


		/// <summary>
		/// Removes an object specified by the key provided from the cache
		/// </summary>
		/// <param name="key"></param>
		public CacheResultCode RemoveFromCache(object key){
			if(_cacheTable.Contains(key)){
				_cacheTable.Remove(key);
				_statistics.DecrementCountBy(1);
				return CacheResultCode.REMOVE_SUCCESS;
			}else{
				return CacheResultCode.NOT_IN_CACHE;
			}
			//do not do this here!  This modifies the collection while we are 
			//iterating it in removeUnusedObjects or removeExpiredObjects
			//timeCached.Remove(key);  	
			//lastHitTimePerKey.Remove(key);	
		}

		#endregion Methods

		#region Properties



		/// <summary>
		/// If true, the items in this cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.
		/// </summary>

		//TODO: Should the popular caching consider number of queries for all time or just 
		//those within the UnusedThreshold limit (or MaxLife limit) ?!?

		public bool UsePopularCaching {
			get {
				return _usePopularCaching;
			}
			set {
				_usePopularCaching = value;
			}
		}

		/// <summary>
		/// No objects will be added to the cache and no queries performed unless this 
		/// is true.  It does not clear the cached data, but items in the cache may go 
		/// stale if it is left disabled longer than the unusedThreshold value.
		/// Also, items may be removed if they are older than the MaxLife setting
		/// </summary>
		public bool Enabled {
			get {
				return _enabled;
			}
			set {
				_enabled = value;
			}
		}

		/// <summary>
		/// The number of minutes an item will remain in cache without any requests 
		/// for it. Set to 0 for unlimited.  This should be less than MaxLife for it
		/// to be effective (unless maxlife is 0).
		/// </summary>
		public int UnusedThreshold {
			get {
				return _unusedThreshold;
			}
			set {
				_unusedThreshold = value;
			}
		}

		/// <summary>
		/// The number of minutes an item will remain in cache regardless of all other 
		/// factors.  Set to zero to disable this behaviour. This should be more than 
		/// the UnusedThreshold or else UnusedThreshold will be uneffective.
		/// </summary>
		public int MaxLife {
			get {
				return _maxLife;
			}
			set {
				_maxLife = value;
			}
		}

		/// <summary>
		/// The maximum number of items to cache for this class. Set to 0 for unlimited.  If unlimited, 
		/// then "Popular Caching" is disabled since it makes no sense.  Also, if you
		/// are lowering this value and the queue is full, some items will be removed from 
		/// the queue.  Which items are removed depends on the "usePopularCaching" setting.
		/// </summary>
		public int MaxItems {
			get {
				return _maxItems;
			}
			set {
				_maxItems = value;
				if(value==0){
					_usePopularCaching = false;
				}
				while(_cacheTable.Count > _maxItems){
					if(_usePopularCaching){
						RemoveLeastPopularKeyFromCache();
					}else{						
						RemoveOldestItemFromCache();
					}
				}
			}
		}

		/// <summary>
		/// Returns a CacheStatistics object for this cache containing metric information
		/// </summary>
		public CacheStatistics CacheStatistics {
			get {
				return _statistics;
			}
		}

		#endregion Properties
	}
	
}
