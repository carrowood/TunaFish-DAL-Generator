using System;
using System.Threading;
using NUnit.Framework;
using System.Diagnostics;
using Cybertivity.CacheLib;

namespace Cybertivity.CacheLib.Test {

	/// <summary>
	/// Uses the NUnit.Framework to test the ObjectCache class
	/// </summary>
	/// 
	[TestFixture]
	public class ObjectCacheTest {

		[SetUp]
		public void SetUp() {
			// ToDo: Insert setup code here
		}

		[TearDown]
		public void TearDown() {
			// ToDo: Insert teardown code here
		}

		[Test]
		public void ConstructionTest() {
			// ToDo: Insert test code here
			Trace.WriteLine("Note: Some of these test may have 1 minute (or so) timers so do not expect instant results...");
		}

		/// <summary>
		/// Tests adding an object and retrieving it from the cache;
		/// </summary>
		[Test]
		public void cacheTest() {
			// ToDo: Insert test code here
		}


		[Test]
		public void maxEntriesStandardTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 10;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = false;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			MockCachedObject mock2 = new MockCachedObject("maxEntriesTest2");
			MockCachedObject mock3 = new MockCachedObject("maxEntriesTest3");
			myCache.Cache(mock1.Name,mock1);
			myCache.Cache(mock2.Name,mock2);
			myCache.Cache(mock3.Name,mock3);
			Assertion.Assert("maxEntries not being respected when in Standard mode!", myCache.CacheStatistics.Count<=2);
			Assertion.Assert("maxEntries did not equal 2!  It was: " + myCache.CacheStatistics.Count, myCache.CacheStatistics.Count==2);
		}

		[Test]
		public void maxEntriesPopularTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 10;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = true;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			MockCachedObject mock2 = new MockCachedObject("maxEntriesTest2");
			MockCachedObject mock3 = new MockCachedObject("maxEntriesTest3");
			myCache.Cache(mock1.Name,mock1);
			myCache.Cache(mock2.Name,mock2);
			myCache.Cache(mock3.Name,mock3);
			Assertion.Assert("maxEntries not being respected when in Popular mode!", myCache.CacheStatistics.Count<=2);
		}

		[Test]
		public void alreadyInCacheTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 1;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = false;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			myCache.Cache(mock1.Name,mock1);
			CacheResultCode returnCode = myCache.Cache(mock1.Name,mock1);
			Assertion.Assert("maxEntries not being respected!", returnCode.Equals(CacheResultCode.ALREADY_IN_CACHE));
		}

		/// <summary>
		/// This test sets the maxEntries to a low number, fills the cache with several keys, 
		/// queries them (raising their popularity) and then tries to add another one that has 
		/// never been queried.  Since the cache is full of more popular items, it should fail.
		/// </summary>
		[Test]
		public void addingUnPopularObjectTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 10;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = true;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			MockCachedObject mock2 = new MockCachedObject("maxEntriesTest2");
			MockCachedObject mock3 = new MockCachedObject("maxEntriesTest3");
			myCache.Cache(mock1.Name,mock1);
			myCache.Cache(mock2.Name,mock2);
			object obj = myCache.QueryCache(mock1.Name);
			obj = myCache.QueryCache(mock1.Name);
			obj = myCache.QueryCache(mock2.Name);
			CacheResultCode successCode = myCache.Cache(mock3.Name,mock3);
			Assertion.Assert("A less popular object was incorrectly added to the cache!", successCode==CacheResultCode.ADDED_TO_CACHE_FAIL);
		}

		[Test]
		public void addingPopularObjectTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 10;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = true;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("addingPopularObjectTest1");
			MockCachedObject mock2 = new MockCachedObject("addingPopularObjectTest2");
			MockCachedObject mock3 = new MockCachedObject("addingPopularObjectTest3");
			myCache.Cache(mock1.Name,mock1);
			myCache.Cache(mock2.Name,mock2);
			object obj1 = myCache.QueryCache(mock1.Name);
			object obj2 = myCache.QueryCache(mock2.Name);
			object obj3 = myCache.QueryCache(mock3.Name);
			object obj4 = myCache.QueryCache(mock3.Name);
			if(obj1==null){
				Trace.WriteLine("addingPopularObjectTest: obj1 WAS NULL");
			}
			object obj5 = myCache.QueryCache(mock3.Name);
			CacheResultCode successCode = myCache.Cache(mock3.Name,mock3);
			Assertion.Assert("A more popular object failed to be added to the cache!", successCode==CacheResultCode.ADDED_TO_CACHE_OK);
		}

		[Test]
		public void removeFromCacheTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 10;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = true;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("addingPopularObjectTest1");
			MockCachedObject mock2 = new MockCachedObject("addingPopularObjectTest2");
			MockCachedObject mock3 = new MockCachedObject("addingPopularObjectTest3");
			myCache.Cache(mock1.Name,mock1);
			myCache.Cache(mock2.Name,mock2);
			object obj1 = myCache.QueryCache(mock1.Name);
			object obj2 = myCache.QueryCache(mock2.Name);
			object obj3 = myCache.QueryCache(mock2.Name);
			myCache.RemoveFromCache(mock2.Name);
			object obj4 = myCache.QueryCache(mock2.Name);
			Assertion.Assert("An object failed to be removed from the cache!", obj4==null);
		}

		[Test]
		public void addingToDisabledCacheTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 1;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = false;
			myCache.CacheConfig.Enabled = false;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			CacheResultCode returnCode = myCache.Cache(mock1.Name,mock1);
			Assertion.Assert("Cached occured while disabled!!", returnCode.Equals(CacheResultCode.ADDED_TO_CACHE_FAIL));
		}

		[Test]
		public void queryingFromDisabledCacheTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 1;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = false;	
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			myCache.Cache(mock1.Name,mock1);
			myCache.CacheConfig.Enabled = false;
			object obj = myCache.QueryCache(mock1.Name);
			Assertion.Assert("Cache query occured while disabled!!", obj == null);
			myCache.CacheConfig.Enabled = true;
			obj = myCache.QueryCache(mock1.Name);
			Assertion.Assert("Cache query failed after being re-enabled!!", obj != null);
		}

		[Test]
		public void flushTest(){
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 1;
			myCache.CacheConfig.MaxItems = 2;
			myCache.CacheConfig.UsePopularCaching = false;
			myCache.CacheConfig.Enabled = true;
			MockCachedObject mock1 = new MockCachedObject("maxEntriesTest1");
			myCache.Cache(mock1.Name,mock1);
			myCache.Flush();
			object obj = myCache.QueryCache(mock1.Name);
			Assertion.Assert("Flush failed!", obj==null);
		}



		/// <summary>
		/// Tests adding an object and retrieving it from the cache after it has became stale;
		/// </summary>
		[Test]
		public void staleTest() {
			ObjectCache myCache = new ObjectCache("MockCachedObject");
			myCache.CacheConfig.UnusedThreshold = 1;
			myCache.CacheConfig.MaxItems = 5;
			myCache.CacheConfig.UsePopularCaching = true;
			MockCachedObject mock = new MockCachedObject("staleTest");
			myCache.Cache(mock.Name,mock);
			Trace.WriteLine("Falling asleep for a 1 minute to test stale objects...");
			Thread.Sleep(60100); //a little more than a minute
			object obj = myCache.QueryCache(mock.Name);
			Assertion.Assert("Stale object was not removed!", obj==null);
		}

	}


	public class MockCachedObject : ICachedObject{
		private string _name = null;		

		public MockCachedObject(string nameArg){
			_name=nameArg;
		}

		public string Name {
			get {
				return _name;
			}
		}

		#region ICachedObject Impl

		/// <summary>
		/// Returns the name of the class for whom it is storing config information
		/// </summary>
		/// <returns></returns>
		public object GetCacheKey(){
			return Convert.ToString(_name) ;
		}

		#endregion ICachedObject Impl

//		public static MockCachedObject getCached(string name){
//			object obj = myCache.QueryCache(name);
//			if(obj==null){
//				return new MockCachedObject(name);
//			}else{
//				return (MockCachedObject) obj;
//			}
//		}
	}
}


