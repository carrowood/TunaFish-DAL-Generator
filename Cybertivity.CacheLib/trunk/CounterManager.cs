using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;

namespace Cybertivity.CacheLib {

	/// <summary>
	/// Manages calls to WMI
	/// </summary>
	public class CounterManager {

		private static Hashtable _counters = new Hashtable();
		private static string  CATEGORY = "DataLayer";
		private static CounterCreationDataCollection _CCDC = null;


		#region Increment Counters
		internal static void IncrementNumberHits(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberHits", 
				PerformanceCounterType.NumberOfItems64,
				"The number of hits for this classes cache");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberCacheHits", 
				PerformanceCounterType.NumberOfItems64,
				"The sum of hits for ALL caches");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberMisses(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberMisses", 
				PerformanceCounterType.NumberOfItems64,
				"The number of misses for this classes cache");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberMisses", 
				PerformanceCounterType.NumberOfItems64,
				"The sum of misses for ALL caches");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberCached(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberCached", 
				PerformanceCounterType.NumberOfItems64,
				"The number of items in this classes cache");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberCached", 
				PerformanceCounterType.NumberOfItems64,
				"The sum of items in ALL caches");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberRequestsDeclined(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberRequestsDeclined", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an add to cache request was declined for this class");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberRequestsDeclined", 
				PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request was declined for ALL caches");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberUpdates(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberUpdates", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an add to cache request resulted in the item, already in the cache, being updated (for this class)");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberUpdates", 
				PerformanceCounterType.NumberOfItems64,
				"The total number of times an add to cache request resulted in the item, already in the cache, being updated (for ALL caches)");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberFlushes(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberFlushes", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times  the cache for this class has been flushed");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberFlushes", 
				PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been flushed");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberQueries(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberQueries", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times the cache for this class has been queried");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberQueries", 
				PerformanceCounterType.NumberOfItems64,
				"The total times all caches have been queried");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberRemovals(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from the cache for this class");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberUnusedRemovals(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberUnusedRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been removed from the cache for this class because it exceeded the UnusedThreshold setting.");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberUnusedRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the UnusedThreshold setting.");

			classCounter.Increment();
			allClassesCounter.Increment();
		}

		internal static void IncrementNumberMaxLifeRemovals(string cacheName){
			PerformanceCounter classCounter = InitializeCounter(
				cacheName+"CacheNumberMaxLifeRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been removed from the cache for this class because it exceeded the MaxLife setting.");

			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalNumberMaxLifeRemovals", 
				PerformanceCounterType.NumberOfItems64,
				"The number of times an item has been explicitely removed from any cache because it exceeded the MaxLife setting.");

			classCounter.Increment();
			allClassesCounter.Increment();
		}


		internal static void IncrementTotalCacheInstances(){
			PerformanceCounter allClassesCounter = InitializeCounter(
				"TotalCacheInstances", 
				PerformanceCounterType.NumberOfItems64,
				"The total number caches that exist.");

			allClassesCounter.Increment();
		}



		#endregion Increment Counters

		#region Init and Setup Counters
		private static PerformanceCounter InitializeCounter(string counterName, 
			PerformanceCounterType type, string help){
			PerformanceCounter counter = (PerformanceCounter) _counters[counterName];
			if(counter==null){
				SetupCategory();
				counter = SetupCounter(counterName, type, help);
				_counters.Add(counterName,counter);
			}
			return counter;
		}


		private static PerformanceCounter SetupCounter(string counterName, PerformanceCounterType type, string help) { 
			CounterCreationData ccd = new CounterCreationData();
			ccd.CounterType = type;
			ccd.CounterName = counterName;
			ccd.CounterHelp = help;
			_CCDC.Add(ccd);

			PerformanceCounter counter = new PerformanceCounter(CATEGORY, counterName, false);
			counter.RawValue=0;

			return counter;
		}

		private static void SetupCategory() {    
			if(_CCDC==null){
				_CCDC = new CounterCreationDataCollection();
			}    
			//You can't add any performance counters to a category once you've created it
			//does deleting it like this delete the data in the existing counters? I don't think so
			if ( PerformanceCounterCategory.Exists(CATEGORY) ){
				PerformanceCounterCategory.Delete(CATEGORY);
			}
			if ( !PerformanceCounterCategory.Exists(CATEGORY) ) {

				// Create the category.
				PerformanceCounterCategory.Create(CATEGORY, 
					"DataLayer performance metrics.", 
					_CCDC);
			}
		}
		#endregion Init and Setup Counters

	}
}
