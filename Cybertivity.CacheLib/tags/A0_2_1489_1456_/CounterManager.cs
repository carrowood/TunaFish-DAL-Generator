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
		private static Hashtable _machineCounters = new Hashtable();
		private static string  _category = "DataLayerCache";
		private static string  _machineCategory = "MachineDataLayerCache";
		private static CounterCreationDataCollection _AppCCDC = null;
		private static CounterCreationDataCollection _MachineCCDC = null;
		private static bool _enableUserMetricsConfig = false;
		private static bool _machineCountersInitialized = false;
		private static bool _countersSkipped = false;

		static CounterManager(){
			_category  = System.Windows.Forms.Application.ProductName+"DataLayerCache";
		}


		#region Increment Counters
		internal static void IncrementNumberHits(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberHits"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberCacheHits"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberCacheHits"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberMisses(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMisses"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMisses"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberMisses"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberCached(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberCached"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberCached"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberCached"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberRequestsDeclined(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberRequestsDeclined"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberRequestsDeclined"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberRequestsDeclined"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberUpdates(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberUpdates"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberUpdates"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberUpdates"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberFlushes(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberFlushes"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberFlushes"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberFlushes"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberQueries(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberQueries"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberQueries"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberQueries"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberRemovals"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberUnusedRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();
		}

		internal static void IncrementNumberMaxLifeRemovals(string cacheName){
			PerformanceCounter c = (PerformanceCounter) _counters[cacheName+"CacheNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _counters["TotalNumberMaxLifeRemovals"];
			if (c!=null) c.Increment();

			c = (PerformanceCounter) _machineCounters["TotalNumberMaxLifeRemovals"];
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

			//CREATE COUNTER COLLECTIONS
			if(_MachineCCDC==null) _MachineCCDC = new CounterCreationDataCollection();
			if(_AppCCDC==null) _AppCCDC = new CounterCreationDataCollection();

			//I can't create a performanceCounter until the category exists
			RecreateCategories();

			//CREATE COUNTERS
			if(!_machineCountersInitialized){
				SetUpMachineTotalCounters();
			}else{
				LoadExistingMachineCounters();
			}
			SetUpApplicationTotalCounters();
			SetUpPerCacheCounters(filteredNames);

			//I can't add performanceCounters to an existing category, so delete and re-add.
			RecreateCategories();

		}

		private static void RecreateCategories(){

			PerformanceCounterCategory[] categories = PerformanceCounterCategory.GetCategories();
			for(int i=0; i<categories.Length ;i++){
				PerformanceCounterCategory cat = (PerformanceCounterCategory) categories[i];
				//System.Diagnostics.Trace.WriteLine("Category=" + cat.CategoryName + "; " + cat.CategoryHelp);
				if(cat.CategoryName==_machineCategory){
					if(cat.GetCounters().Length==0){
						//Delete/Create the category.
						PerformanceCounterCategory.Delete(_machineCategory);
						_machineCountersInitialized = false;
					}else{
						_machineCountersInitialized = true;
					}
				}
			}

			//SETUP CATEGORY
			//You can't add any performance counters to a _category once you've created it
			//deleting it resets any existing counters
			if ( PerformanceCounterCategory.Exists(_category) ){
				PerformanceCounterCategory.Delete(_category);
			}
			if ( !PerformanceCounterCategory.Exists(_category) ) {

				// Create the category.
				PerformanceCounterCategory.Create(_category, 
					"DataLayer object caching metrics.", 
					_AppCCDC);
			}

			if ( !PerformanceCounterCategory.Exists(_machineCategory) ) {

				// Create the category.
				PerformanceCounterCategory.Create(_machineCategory, 
					"DataLayer object caching metrics for all applications on this machine.", 
					_MachineCCDC);
			}else{
				//okay, it exists; but is it populated?
				categories = PerformanceCounterCategory.GetCategories();
				for(int i=0; i<categories.Length ;i++){
					PerformanceCounterCategory cat = (PerformanceCounterCategory) categories[i];
					if(cat.CategoryName==_machineCategory){
						if(cat.GetCounters().Length==0){
							//Delete/Create the category.
							PerformanceCounterCategory.Delete(_machineCategory);
							_machineCountersInitialized = false;
							PerformanceCounterCategory.Create(_machineCategory, 
								"DataLayer object caching metrics for all applications on this machine.", 
								_MachineCCDC);
							_machineCountersInitialized = true;
						}
					}
				}
			}
		}

		private static void LoadExistingMachineCounters(){
			PerformanceCounterCategory[] categories = PerformanceCounterCategory.GetCategories();
			for(int j=0; j<categories.Length ;j++){
				PerformanceCounterCategory cat = (PerformanceCounterCategory) categories[j];
				if(cat.CategoryName==_machineCategory){
					PerformanceCounter[] counters = cat.GetCounters();
					for(int i=0;i<counters.Length;i++){
						PerformanceCounter c = counters[i];
						c.ReadOnly = false;
						_machineCounters.Add(c.CounterName,c);
					}
				}
			}
		}

		private static void SetUpMachineTotalCounters(){
			SetUpTotalCounters(_machineCounters, _MachineCCDC,_machineCategory);
		}

		private static void SetUpApplicationTotalCounters(){
			SetUpTotalCounters(_counters, _AppCCDC,_category);
		}

		private static void SetUpTotalCounters(Hashtable counters, CounterCreationDataCollection ccdc, string category){
			PerformanceCounter c = null;

			c = CreateNewCounter(category, ccdc, "TotalCacheInstances", PerformanceCounterType.NumberOfItems64,
				"The total number caches that exist.");
			counters.Add("TotalCacheInstances",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the MaxLife setting.");
			counters.Add("TotalNumberMaxLifeRemovals",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the UnusedThreshold setting.");
			counters.Add("TotalNumberUnusedRemovals",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache");
			counters.Add("TotalNumberRemovals",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberQueries", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been queried");
			counters.Add("TotalNumberQueries",c	);

			c = CreateNewCounter(category, ccdc, "TotalNumberFlushes", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been flushed");
			counters.Add("TotalNumberFlushes",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberUpdates", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request resulted in the item, already in the cache, being updated (for ALL caches)");
			counters.Add("TotalNumberUpdates",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request was declined for ALL caches");
			counters.Add("TotalNumberRequestsDeclined",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberCached", PerformanceCounterType.NumberOfItems64,
				"The sum of items in ALL caches");
			counters.Add("TotalNumberCached",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberMisses", PerformanceCounterType.NumberOfItems64,
				"The sum of misses for ALL caches");
			counters.Add("TotalNumberMisses",c);

			c = CreateNewCounter(category, ccdc, "TotalNumberCacheHits", PerformanceCounterType.NumberOfItems64,
				"The sum of hits for ALL caches");
			counters.Add("TotalNumberCacheHits",c);

		}


		private static void SetUpPerCacheCounters(ArrayList names){
			PerformanceCounter c = null;

			for(int i=0;i<names.Count;i++){

				string cacheName = (string) names[i];

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberHits", PerformanceCounterType.NumberOfItems64,
					"The number of hits for this classes cache");
				_counters.Add(cacheName+"CacheNumberHits",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberMisses", PerformanceCounterType.NumberOfItems64,
					"The number of misses for this classes cache");
				_counters.Add(cacheName+"CacheNumberMisses",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberCached", PerformanceCounterType.NumberOfItems64,
					"The number of items in this classes cache");
				_counters.Add(cacheName+"CacheNumberCached",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request was declined for this class");
				_counters.Add(cacheName+"CacheNumberRequestsDeclined",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberUpdates", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request resulted in the item, already in the cache, being updated (for this class)");
				_counters.Add(cacheName+"CacheNumberUpdates",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the MaxLife setting.");
				_counters.Add(cacheName+"CacheNumberMaxLifeRemovals",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+cacheName+"CacheNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the UnusedThreshold setting.");
				_counters.Add(cacheName+"CacheNumberUnusedRemovals",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been explicitely removed from the cache for this class");
				_counters.Add(cacheName+"CacheNumberRemovals",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberQueries", PerformanceCounterType.NumberOfItems64,
					"The number of times the cache for this class has been queried");
				_counters.Add(cacheName+"CacheNumberQueries",c);

				c = CreateNewCounter(_category, _AppCCDC, cacheName+"CacheNumberFlushes", PerformanceCounterType.NumberOfItems64,
					"The number of times  the cache for this class has been flushed");
				_counters.Add(cacheName+"CacheNumberFlushes",c);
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
					temp = values[name];
					if(temp!=null) {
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


		private static PerformanceCounter CreateNewCounter(string category, CounterCreationDataCollection ccdc, 
			string counterName, PerformanceCounterType type, string help) {
 
			CounterCreationData ccd = new CounterCreationData();
			ccd.CounterType = type;
			ccd.CounterName = counterName;
			ccd.CounterHelp = help;
			if(ccdc.Count<64){
				ccdc.Add(ccd);
			}else{
				//only write error once
				if(!_countersSkipped){
					System.Diagnostics.Trace.WriteLine("Error: Only 64 counters can be added to a CounterCreationDataCollection.  Some have been skipped.");
					_countersSkipped = true;
				}
			}

			PerformanceCounter counter = new PerformanceCounter(category, counterName, false);
			counter.RawValue=0;

			return counter;
		}

		
		#endregion Init and Setup Counters

	}
}
