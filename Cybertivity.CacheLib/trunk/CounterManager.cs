using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Diagnostics;

namespace Cybertivity.CacheLib {

	/// <summary>
	/// Manages calls to WMI
	/// </summary>
	public class CounterManager {

		private static Hashtable _counters = new Hashtable();
		private static string  _category = "DataLayer";
		private static CounterCreationDataCollection _CCDC = null;
		private static bool _enableUserMetricsConfig = false;

		static CounterManager(){
			_category  = "DataLayer"; //todo - use appname + "cache"
		}


		#region Increment Counters
		internal static void IncrementNumberHits(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberHits"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberCacheHits"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberMisses(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMisses"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMisses"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberCached(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberCached"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberCached"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberRequestsDeclined(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberRequestsDeclined"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberRequestsDeclined"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberUpdates(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberUpdates"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberUpdates"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberFlushes(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberFlushes"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberFlushes"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberQueries(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberQueries"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberQueries"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberRemovals"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberUnusedRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberMaxLifeRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementTotalCacheInstances(){
			PerformanceCounter c = (PerformanceCounter) _counters["TotalCacheInstances"];
			if (c!=null) c.Increment();
		}



		#endregion Increment Counters

		#region Init and Setup Counters

		/// <summary>
		/// This will create the performance counters for the caches.  This MUST be called
		/// only once, before any counters have been added for any cache items.  You cannot
		/// add counters to a _category once it is created so if this is called again, we delete 
		/// and recreate the _category.  Any previous counters will remain but they will be reset.
		/// 
		/// The config file is check to see if any of these are disabled.  If they are, then the
		/// corresponding counters are not added.  If the config file is changed it requires an application
		/// restart to enable them.
		/// </summary>
		/// <param name="names">An arraylist of strings.  Counters will be created for each of these.</param>
		/// <param name="enableUserMetricsConfig"></param>
		public static void InitializeCounters(ArrayList names, bool enableUserMetricsConfig){
			ArrayList filteredNames;

			_enableUserMetricsConfig = enableUserMetricsConfig;

			//respect user configuration if allowed
			filteredNames = FilterCounters(names);		

			//CREATE COUNTERS
			if(_CCDC==null){
				_CCDC = new CounterCreationDataCollection();
			}    

			SetUpMasterCounters();
			SetUpPerCacheCounters(names);

			//SETUP CATEGORY
			//You can't add any performance counters to a _category once you've created it
			//deleting it does reset any existing counters
			if ( PerformanceCounterCategory.Exists(_category) ){
				PerformanceCounterCategory.Delete(_category);
			}
			if ( !PerformanceCounterCategory.Exists(_category) ) {

				// Create the _category.
				PerformanceCounterCategory.Create(_category, 
					"DataLayer performance metrics.", 
					_CCDC);
			}

		}

		private static void SetUpMasterCounters(){
			_counters.Add("TotalCacheInstances",
					CreateNewCounter("TotalCacheInstances", PerformanceCounterType.NumberOfItems64,
						"The total number caches that exist.")
				);

			_counters.Add("TotalNumberMaxLifeRemovals",
				CreateNewCounter("TotalNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the MaxLife setting.")
				);

			_counters.Add("TotalNumberUnusedRemovals",
				CreateNewCounter("TotalNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the UnusedThreshold setting.")
				);

			_counters.Add("TotalNumberRemovals",
				CreateNewCounter("TotalNumberRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache")
				);

			_counters.Add("TotalNumberQueries",
				CreateNewCounter("TotalNumberQueries", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been queried")
				);

			_counters.Add("TotalNumberFlushes",
				CreateNewCounter("TotalNumberFlushes", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been flushed")
				);

			_counters.Add("TotalNumberUpdates",
				CreateNewCounter("TotalNumberUpdates", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request resulted in the item, already in the cache, being updated (for ALL caches)")
				);

			_counters.Add("TotalNumberRequestsDeclined",
				CreateNewCounter("TotalNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request was declined for ALL caches")
				);

			_counters.Add("TotalNumberCached",
				CreateNewCounter("TotalNumberCached", PerformanceCounterType.NumberOfItems64,
				"The sum of items in ALL caches")
				);

			_counters.Add("TotalNumberMisses",
				CreateNewCounter("TotalNumberMisses", PerformanceCounterType.NumberOfItems64,
				"The sum of misses for ALL caches")
				);

			_counters.Add("TotalNumberCacheHits",
				CreateNewCounter("TotalNumberCacheHits", PerformanceCounterType.NumberOfItems64,
				"The sum of hits for ALL caches")
				);

		}

		private static void SetUpPerCacheCounters(ArrayList names){

			for(int i=0;i<names.Count;i++){

				string cacheName = (string) names[i];

				_counters.Add(cacheName+"CacheNumberHits",
					CreateNewCounter(cacheName+"CacheNumberHits", PerformanceCounterType.NumberOfItems64,
					"The number of hits for this classes cache")
					);

				_counters.Add(cacheName+"CacheNumberMisses",
					CreateNewCounter(cacheName+"CacheNumberMisses", PerformanceCounterType.NumberOfItems64,
					"The number of misses for this classes cache")
					);

				_counters.Add(cacheName+"CacheNumberCached",
					CreateNewCounter(cacheName+"CacheNumberCached", PerformanceCounterType.NumberOfItems64,
					"The number of items in this classes cache")
					);

				_counters.Add(cacheName+"CacheNumberRequestsDeclined",
					CreateNewCounter(cacheName+"CacheNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request was declined for this class")
					);

				_counters.Add(cacheName+"CacheNumberUpdates",
					CreateNewCounter(cacheName+"CacheNumberUpdates", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request resulted in the item, already in the cache, being updated (for this class)")
					);

				_counters.Add(cacheName+"CacheNumberMaxLifeRemovals",
					CreateNewCounter(cacheName+"CacheNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the MaxLife setting.")
					);

				_counters.Add(cacheName+"CacheNumberUnusedRemovals",
					CreateNewCounter(cacheName+cacheName+"CacheNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the UnusedThreshold setting.")
					);

				_counters.Add(cacheName+"CacheNumberRemovals",
					CreateNewCounter(cacheName+"CacheNumberRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been explicitely removed from the cache for this class")
					);

				_counters.Add(cacheName+"CacheNumberQueries",
					CreateNewCounter(cacheName+"CacheNumberQueries", PerformanceCounterType.NumberOfItems64,
					"The number of times the cache for this class has been queried")
					);

				_counters.Add(cacheName+"CacheNumberFlushes",
					CreateNewCounter(cacheName+"CacheNumberFlushes", PerformanceCounterType.NumberOfItems64,
					"The number of times  the cache for this class has been flushed")
					);
			}
		}

		/// <summary>
		/// Given a list of table names, it determines which ones will have counters associated
		/// with them.
		/// </summary>
		/// <param name="names"></param>
		/// <returns></returns>
		private static ArrayList FilterCounters(ArrayList names){
			ArrayList filteredNames = new ArrayList(names.Count);
			string temp = string.Empty;
			bool enabledByDefault = true;

			NameValueCollection values = (NameValueCollection) ConfigurationSettings.GetConfig("Metrics");

			if(_enableUserMetricsConfig){
				if(values!=null) temp = values["EnabledByDefault"];
			
				if(temp.ToLower()=="false" || temp=="0" || temp.ToLower()=="no"){
					enabledByDefault = false;
				}
			}

			for(int i=0; i<names.Count; i++){  //for each name
				string name = (string) names[i];

				//check config file
				if(_enableUserMetricsConfig && values!=null){
					temp = values[name].ToLower()+"base";
					if(name.ToLower()==temp.ToLower()){
						if(temp.ToLower()=="true" || temp=="1" || temp.ToLower()=="yes"){
							filteredNames.Add(name);	
						}						
					}else{
						//not in the config file; use default
						if(enabledByDefault) filteredNames.Add(name);	
					}
				}else{
					filteredNames.Add(name);					
				}
				temp = string.Empty;
			}

			return filteredNames;
		}


		private static PerformanceCounter CreateNewCounter(string counterName, PerformanceCounterType type, string help) { 
			CounterCreationData ccd = new CounterCreationData();
			ccd.CounterType = type;
			ccd.CounterName = counterName;
			ccd.CounterHelp = help;
			_CCDC.Add(ccd);

			PerformanceCounter counter = new PerformanceCounter(_category, counterName, false);
			counter.RawValue=0;

			return counter;
		}

		
		#endregion Init and Setup Counters

	}
}
