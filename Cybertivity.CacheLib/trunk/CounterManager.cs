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
		private static bool _countersSkipped = false;
		private static ArrayList _names;

		static CounterManager(){
			_category  = System.Windows.Forms.Application.ProductName;//+"DataLayerCache";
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

			_names = names;

			ArrayList filteredNames;

			_enableUserMetricsConfig = enableUserMetricsConfig;

			//respect user configuration if allowed
			filteredNames = FilterCounters(names);		

			//CREATE COUNTERS
			if (!PerformanceCounterCategory.Exists(_machineCategory)){
				SetUpMachineTotalCounters();
			}else{
				LoadExistingMachineCounters();
			}
			//SetUpApplicationTotalCounters();
			SetUpPerCacheCounters(filteredNames);

		}

		private static void CreateCategory(string name, string desc, CounterCreationDataCollection ccdc, bool overwriteExisting){
			if(overwriteExisting){
				DeleteCategory(name);
				PerformanceCounterCategory.Create(name, desc, ccdc);
			}else if (!PerformanceCounterCategory.Exists(name)){
				PerformanceCounterCategory.Create(name, desc, ccdc);
			}
		}

		private static void DeleteCategory(string name){
			if ( PerformanceCounterCategory.Exists(name) ){
				PerformanceCounterCategory.Delete(name);
			}
		}
/*
		private bool CategoryExists(string name){
			PerformanceCounterCategory[] categories = PerformanceCounterCategory.GetCategories();
			for(int i=0; i<categories.Length ;i++){
				PerformanceCounterCategory cat = (PerformanceCounterCategory) categories[i];
				//System.Diagnostics.Trace.WriteLine("Category=" + cat.CategoryName + "; " + cat.CategoryHelp);
				if(cat.CategoryName==_machineCategory){
					return exists;
				}
			}
			return false;
		}
*//*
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
*/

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
			if(_MachineCCDC==null) _MachineCCDC = new CounterCreationDataCollection();

			SetUpTotalCCDs(_machineCounters, _MachineCCDC,_machineCategory);

			//I can't add performanceCounters to an existing category, so delete and re-add.
			//DeleteCategory(_machineCategory);
			CreateCategory(_machineCategory, 
				"DataLayer object caching metrics for all applications on this machine.", 
				_MachineCCDC, false);

			CreateCounters(_machineCategory,_MachineCCDC,_machineCounters);
		}

		private static void SetUpApplicationTotalCounters(){
			if(_AppCCDC==null) _AppCCDC = new CounterCreationDataCollection();

			SetUpTotalCCDs(_counters, _AppCCDC,_category);

			//I can't add performanceCounters to an existing category, so delete and re-add.
			DeleteCategory(_category);
			CreateCategory(_category, "DataLayer object caching metrics.", _AppCCDC, true);

			CreateCounters(_category,_AppCCDC,_counters);
		}


		private static void SetUpPerCacheCounters(ArrayList names){
			CounterCreationDataCollection tempCCDC;

			for(int i=0;i<names.Count;i++){

				string cacheName = (string) names[i];
				string categoryName = _category + ":" + cacheName;
				tempCCDC = new CounterCreationDataCollection();

				CreateCCD(categoryName, tempCCDC, "CacheNumberHits", PerformanceCounterType.NumberOfItems64,
					"The number of hits for this classes cache");

				CreateCCD(categoryName, tempCCDC, "CacheNumberMisses", PerformanceCounterType.NumberOfItems64,
					"The number of misses for this classes cache");

				CreateCCD(categoryName, tempCCDC, "CacheNumberCached", PerformanceCounterType.NumberOfItems64,
					"The number of items in this classes cache");

				CreateCCD(categoryName, tempCCDC, "CacheNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request was declined for this class");

				CreateCCD(categoryName, tempCCDC, "CacheNumberUpdates", PerformanceCounterType.NumberOfItems64,
					"The number of times an add to cache request resulted in the item, already in the cache, being updated (for this class)");

				CreateCCD(categoryName, tempCCDC, "CacheNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the MaxLife setting.");

				CreateCCD(categoryName, tempCCDC, "CacheNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been removed from the cache for this class because it exceeded the UnusedThreshold setting.");

				CreateCCD(categoryName, tempCCDC, "CacheNumberRemovals", PerformanceCounterType.NumberOfItems64,
					"The number of times an item has been explicitely removed from the cache for this class");

				CreateCCD(categoryName, tempCCDC, "CacheNumberQueries", PerformanceCounterType.NumberOfItems64,
					"The number of times the cache for this class has been queried");

				CreateCCD(categoryName, tempCCDC, "CacheNumberFlushes", PerformanceCounterType.NumberOfItems64,
					"The number of times  the cache for this class has been flushed");

				//create category... add...
				DeleteCategory(categoryName);
				CreateCategory(categoryName, "DataLayer object caching metrics for the " + cacheName + "class.", 
					tempCCDC, true);

				CreateCounters(categoryName,tempCCDC,_counters, cacheName + ":");
			}
		}

		private static void SetUpTotalCCDs(Hashtable counters, CounterCreationDataCollection ccdc, string category){
			CreateCCD(category, ccdc, "TotalCacheInstances", PerformanceCounterType.NumberOfItems64,
				"The total number caches that exist.");

			CreateCCD(category, ccdc, "TotalNumberMaxLifeRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the MaxLife setting.");

			CreateCCD(category, ccdc, "TotalNumberUnusedRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the UnusedThreshold setting.");

			CreateCCD(category, ccdc, "TotalNumberRemovals", PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache");

			CreateCCD(category, ccdc, "TotalNumberQueries", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been queried");

			CreateCCD(category, ccdc, "TotalNumberFlushes", PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been flushed");

			CreateCCD(category, ccdc, "TotalNumberUpdates", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request resulted in the item, already in the cache, being updated (for ALL caches)");

			CreateCCD(category, ccdc, "TotalNumberRequestsDeclined", PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request was declined for ALL caches");

			CreateCCD(category, ccdc, "TotalNumberCached", PerformanceCounterType.NumberOfItems64,
				"The sum of items in ALL caches");

			CreateCCD(category, ccdc, "TotalNumberMisses", PerformanceCounterType.NumberOfItems64,
				"The sum of misses for ALL caches");

			CreateCCD(category, ccdc, "TotalNumberCacheHits", PerformanceCounterType.NumberOfItems64,
				"The sum of hits for ALL caches");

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



		private static void CreateCounters(string category, CounterCreationDataCollection ccdc, 
			Hashtable counters, string prefix){
			//loops through all ccd's in a ccdc and create a counter, and adds to the given hashtable
			//for later use
			IEnumerator ccdcEnum = ccdc.GetEnumerator();
			while(ccdcEnum.MoveNext()){
				CounterCreationData ccd = (CounterCreationData) ccdcEnum.Current;

				PerformanceCounterCategory.GetCategories();
				PerformanceCounter counter = new PerformanceCounter(category, ccd.CounterName, false);
				//counter.ReadOnly = false;
				counter.RawValue=0;

				counters.Add(prefix + ccd.CounterName, counter);
			}
		}

		private static void CreateCounters(string category, CounterCreationDataCollection ccdc, 
			Hashtable counters){
			CreateCounters(category, ccdc, counters, string.Empty);
		}

		private static void CreateCCD(string category, CounterCreationDataCollection ccdc, 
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
		}

		/// <summary>
		/// To be called when an application exits.  This should remove any categories/counters that need to be removed.
		/// </summary>
		public static void CleanUpCategories(){
			for(int i=0; i<_names.Count; i++){  //for each name
				string name = (string) _names[i];
				if ( PerformanceCounterCategory.Exists(_category + ":" +  name) ){
					PerformanceCounterCategory.Delete(_category + ":" +  name);
				}
			}

			if ( PerformanceCounterCategory.Exists(_category) ){
				PerformanceCounterCategory.Delete(_category);
			}

			if ( PerformanceCounterCategory.Exists(_machineCategory) ){
				//we do not know if we are the only app using this category.  Do not delete
				//PerformanceCounterCategory.Delete(_machineCategory);
			}
		}

		
		#endregion Init and Setup Counters

	}
}
