using System;
using System.Threading;
using System.Diagnostics;
using System.Data.SqlClient;
using NUnit.Framework;
using Teletrack.Common.DataLayer.DBObjects;
using Teletrack.Common.DataLayer;
using Cybertivity.CacheLib;

namespace Teletrack.Common.DataLayer{

	/// <summary>
	/// Uses the NUnit.Framework to test the Address class
	/// </summary>
	/// 
	[TestFixture]
	public class AddressTest {

		private static string _connString = string.Empty;
		private static DataLayer _dl = null;
		private int key1 = -1;
		private int key2 = -1;

		[SetUp]
		public void SetUp() {
			_connString = "server=127.0.0.1;database=Chris;integrated security=SSPI;";
			_dl = new DataLayer(_connString);
		}

		/// <summary>
		/// After each test
		/// </summary>
		[TearDown]
		public void TearDown() {

		}

		/// <summary>
		/// The main thing we are looking for here is that the class knows not to make
		/// any db calls for these objects.  If it does, you will get an object is null
		/// error
		/// </summary>
		[Test]
		public void CreateDBLess() {
			Address add1 = new Address();
			Address add2 = new Address();
			Assertion.Assert("Nonpersistable object did not return false on Commit", add2.Commit()==false);
			Assertion.Assert("Nonpersistable object did not return false on DeleteByAddressId", add2.DeleteByAddressId()==false);
			Assertion.Assert("Nonpersistable object did not return false on DeleteByRowguid", add2.DeleteByRowguid()==false);
			Assertion.Assert("The populated flag returns true for a nonpersistable object", add1.PopulatedFromDatabase==false);
			Assertion.Assert("The populated flag returns true for a nonpersistable object", add1.PopulatedFromDatabase==false);
		}
	
		
		/// <summary>
		/// Inserts a new address and checks to see if the addressID was updated
		/// </summary>
		[Test]
		public void InsertNew() {

			Address add1 = _dl.Address();
			PopulateMembers(add1,1);
			
			bool success = add1.Commit();

			key2 = add1.AddressId;

			Assertion.Assert(
				"Insert failed, key = " + add1.AddressId, 
				success
				);

			if(success){
				Assertion.Assert(
					"Commit reported a successful insert but the AddressId was not updated", 
					add1.AddressId != -1
					);
			}
			Assertion.Assert("Commit reported a successful insert but the populated flag returns false", add1.PopulatedFromDatabase==true);
		}

		[Test]
		public void GetByRowguid() {

			Address add1 = _dl.Address();
			PopulateMembers(add1,1);
			
			bool success = add1.Commit();

			Guid g = add1.Rowguid;

			Assertion.Assert("Insert failed, key = " + add1.AddressId, success);

			Address add2 = Address.GetByRowguid(_dl,g);			

			Assertion.Assert("Failed to return a known address by rowguid", add2!=null);
			if(add2!=null){
				Assertion.Assert("The populated flag returned false", add2.PopulatedFromDatabase==true);
			}

			add1.DeleteByRowguid();
		}


		/// <summary>
		/// Inserts a new address, pulls it back from the db, and checks each value.
		/// If you run this test by itself instead of inthe suite, be sure and delete the
		/// row or this test will blow up next time due to a dup rowguid.
		/// </summary>
		[Test]
		public void CheckPopulatedValues() {

			Address add1 = _dl.Address();
			PopulateMembers(add1,2);
			add1.Rowguid = new Guid("12345678901234567890123456789012");
			
			bool success = add1.Commit();

			Assertion.Assert(
				"Insert failed, key = " + add1.AddressId, 
				success
				);

			if(success){
				key1 = add1.AddressId;
				Assertion.Assert(
					"Commit reported a successful insert but the AddressId was not updated", 
					add1.AddressId != -1
					);

				Assertion.Assert("Commit reported a successful insert but the populated flag returns false", add1.PopulatedFromDatabase==true);

				add1 = null;
				add1 = _dl.Address(key1);

				Assertion.Assert(
					"Populate failed to set the correct value for CellPhone", 
					add1.CellPhone.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for City", 
					add1.City.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for DateOfBirth", 
					add1.DateOfBirth.Trim() == "2"
					);
				/*Assertion.Assert(
					"Populate failed to set the correct value for Datetime", 
					add1.Datetime.Trim() == "2"
					);*/
				Assertion.Assert(
					"Populate failed to set the correct value for DriverLicNum", 
					add1.DriverLicNum.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for DriverLicState", 
					add1.DriverLicState.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for FirstName", 
					add1.FirstName.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Generation", 
					add1.Generation.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Hmphone", 
					add1.Hmphone.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for LastName", 
					add1.LastName.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for MiddleName", 
					add1.MiddleName.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Occupation", 
					add1.OtherPhone.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Pager", 
					add1.Pager.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Rowguid", 
					add1.Rowguid.ToString().Trim() == "12345678-9012-3456-7890-123456789012"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for SocialNum", 
					add1.SocialNum.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for State", 
					add1.State.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for StreetDirection", 
					add1.StreetDirection.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for StreetNumber", 
					add1.StreetNumber.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Suite", 
					add1.Suite.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for TransNum", 
					add1.TransNum.Trim() == "2"
					);
				Assertion.Assert(
					"Populate failed to set the correct value for Wkcity", 
					add1.Wkcity.Trim() == "2"
					);
			
			}
		}


		/// <summary>
		/// Populates a new address manually; then populats from the databse;
		/// Each field should have changed. 
		/// </summary>
		[Test]
		public void CheckPopulatedValues2() {

			Address add1 = _dl.Address();
			PopulateMembers(add1,3);
			add1.Rowguid = new Guid("33333333333333333333333333333312");

			
			add1 = _dl.Address(key1);

			Assertion.Assert(
				"Commit reported a successful insert but the AddressId was not updated", 
				add1.AddressId != -1
				);

			Assertion.Assert("Commit reported a successful insert but the populated flag returns false", add1.PopulatedFromDatabase==true);

			add1 = null;
			add1 = _dl.Address(key1);

			Assertion.Assert(
				"Populate failed to set the correct value for CellPhone", 
				add1.CellPhone.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for City", 
				add1.City.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for DateOfBirth", 
				add1.DateOfBirth.Trim() == "2"
				);
			/*Assertion.Assert(
					"Populate failed to set the correct value for Datetime", 
					add1.Datetime.Trim() == "2"
					);*/
			Assertion.Assert(
				"Populate failed to set the correct value for DriverLicNum", 
				add1.DriverLicNum.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for DriverLicState", 
				add1.DriverLicState.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for FirstName", 
				add1.FirstName.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Generation", 
				add1.Generation.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Hmphone", 
				add1.Hmphone.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for LastName", 
				add1.LastName.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for MiddleName", 
				add1.MiddleName.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Occupation", 
				add1.OtherPhone.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Pager", 
				add1.Pager.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Rowguid", 
				add1.Rowguid.ToString().Trim() == "12345678-9012-3456-7890-123456789012"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for SocialNum", 
				add1.SocialNum.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for State", 
				add1.State.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for StreetDirection", 
				add1.StreetDirection.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for StreetNumber", 
				add1.StreetNumber.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Suite", 
				add1.Suite.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for TransNum", 
				add1.TransNum.Trim() == "2"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Wkcity", 
				add1.Wkcity.Trim() == "2"
				);
			
			
		}
	

		/// <summary>
		/// populate prev, change, update, set null, populate, verify chsnges
		/// </summary>
		[Test]
		public void Update() {
			Address add1 = _dl.Address(key1);
			Assertion.Assert("Populated flag returns false after populate", add1.PopulatedFromDatabase==true);

			PopulateMembers(add1,4);
			add1.AddressId = key1;
			add1.Rowguid = new Guid("44444444444444444444444444444412");
			add1.Commit();
			Assertion.Assert("Populated flag returns false after commit", add1.PopulatedFromDatabase==true);

			add1 = null;
			add1 = _dl.Address(key1);

			Assertion.Assert(
				"Populate failed to set the correct value for CellPhone", 
				add1.CellPhone.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for City", 
				add1.City.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for DateOfBirth", 
				add1.DateOfBirth.Trim() == "4"
				);
			/*Assertion.Assert(
					"Populate failed to set the correct value for Datetime", 
					add1.Datetime.Trim() == "4"
					);*/
			Assertion.Assert(
				"Populate failed to set the correct value for DriverLicNum", 
				add1.DriverLicNum.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for DriverLicState", 
				add1.DriverLicState.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for FirstName", 
				add1.FirstName.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Generation", 
				add1.Generation.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Hmphone", 
				add1.Hmphone.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for LastName", 
				add1.LastName.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for MiddleName", 
				add1.MiddleName.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Occupation", 
				add1.OtherPhone.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Pager", 
				add1.Pager.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Rowguid", 
				add1.Rowguid.ToString().Trim() == "44444444-4444-4444-4444-444444444412"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for SocialNum", 
				add1.SocialNum.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for State", 
				add1.State.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for StreetDirection", 
				add1.StreetDirection.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for StreetNumber", 
				add1.StreetNumber.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Suite", 
				add1.Suite.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for TransNum", 
				add1.TransNum.Trim() == "4"
				);
			Assertion.Assert(
				"Populate failed to set the correct value for Wkcity", 
				add1.Wkcity.Trim() == "4"
				);
		}


		/// <summary>
		/// This test creates a cache with maxItems set to 2.  Then it inserts
		/// 3 objects; There should only be 2 in the cache.
		/// </summary>
		[Test]
		public void MaxEntriesCacheTest(){

			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = false;

			//create addresses
			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address add2 = _dl.Address();
			PopulateMembers(add2,8);
			success = add2.Commit();

			Address add3 = _dl.Address();
			PopulateMembers(add3,7);
			success = add3.Commit();
			
			Assertion.Assert("maxEntries not being respected when in Standard mode!", Address.CacheStatistics.Count<=2);
			Assertion.Assert("maxEntries did not equal 2!  It was: " + Address.CacheStatistics.Count, Address.CacheStatistics.Count==2);

			add1.DeleteByAddressId();
			add2.DeleteByAddressId();
			add3.DeleteByAddressId();
		}


		/// <summary>
		/// Sames as MaxEntriesCacheTest except UsePopularCaching is turned on.
		/// </summary>
		[Test]
		public void maxEntriesPopularTest(){
			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address add2 = _dl.Address();
			PopulateMembers(add2,8);
			success = add2.Commit();

			Address add3 = _dl.Address();
			PopulateMembers(add3,7);
			success = add3.Commit();

			Assertion.Assert("maxEntries not being respected when in Popular mode!", Address.CacheStatistics.Count<=2);
			Assertion.Assert("maxEntries did not equal 2!  It was: " + Address.CacheStatistics.Count, Address.CacheStatistics.Count==2);

			add1.DeleteByAddressId();
			add2.DeleteByAddressId();
			add3.DeleteByAddressId();
		}

		/// <summary>
		/// This test sets the maxEntries to 2, fills the cache with 2 objects, 
		/// queries them (raising their popularity) and then tries to add another one that has 
		/// never been queried.  Since the cache is full of more popular items, it should not
		/// add the new one.
		/// </summary>
		[Test]
		public void AddingUnPopularObjectTest(){

			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address.FlushCache();

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address add2 = _dl.Address();
			PopulateMembers(add2,8);
			success = add2.Commit();

			//cache queries
			Address add3 = _dl.Address(add1.AddressId);
			Address add4 = _dl.Address(add2.AddressId);
			Address add5 = _dl.Address(add2.AddressId);
			Address add6 = _dl.Address(add2.AddressId);

			//add one with no popularity
			Address add7 = _dl.Address();
			PopulateMembers(add7,6);
			success = add7.Commit();
			
			bool inCache = Address.QueryCache(add7.AddressId);

			Assertion.Assert("A less popular object was incorrectly added to the cache!", !inCache);

			add1.DeleteByAddressId();
			add2.DeleteByAddressId();
			add3.DeleteByAddressId();
			add4.DeleteByAddressId();
			add5.DeleteByAddressId();
			add6.DeleteByAddressId();
			add7.DeleteByAddressId();
		}

		/// <summary>
		/// This test adds 2 items to a cache that can only hold 2 items.  Then a third
		/// is created, but not added to the cache.  We query it a few times to make sure
		/// it is more popular than anything in the cache and then add it.  It should
		/// be added and bump one of the less popular objects.
		/// </summary>
		[Test]
		public void AddingPopularObjectTest(){
			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address add2 = _dl.Address();
			PopulateMembers(add2,8);
			success = add2.Commit();

			Address.CacheConfiguration.Enabled = false;
			Address add3 = _dl.Address();
			PopulateMembers(add3,7);
			success = add3.Commit();
			Address.CacheConfiguration.Enabled = true;

			//query the cache for the uncached object
			Address add4 = _dl.Address(add3.AddressId);
			Address add5 = _dl.Address(add3.AddressId);
			Address add6 = _dl.Address(add3.AddressId);
			Address add7 = _dl.Address(add3.AddressId);

			success = add3.Commit();

			object o = Address.QueryCache(add3.AddressId);

			Assertion.Assert("A more popular object failed to be added to the cache!", o!=null);
			Assertion.Assert(" Egad! There should be exactly 2 items in the cache!", Address.CacheStatistics.Count==2);

			add1.DeleteByAddressId();
			add2.DeleteByAddressId();
			add3.DeleteByAddressId();

		}

		/// <summary>
		/// Checks to see if caching is really disabled
		/// </summary>
		[Test]
		public void AddingToDisabledCacheTest(){
			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = false;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address.FlushCache();

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			bool inCache = Address.QueryCache(add1.AddressId);

			Assertion.Assert("Cached occured while disabled!!", !inCache);

			add1.DeleteByAddressId();
		}

		[Test]
		public void QueryingFromDisabledCacheTest(){
			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 10; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address.FlushCache();

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address.CacheConfiguration.Enabled = false;
			bool inCache = Address.QueryCache(add1.AddressId);
			Assertion.Assert("Cache query occured while disabled!!", !inCache);

			Address.CacheConfiguration.Enabled = true;
			inCache = Address.QueryCache(add1.AddressId);
			Assertion.Assert("Cache query failed after being re-enabled!!", inCache);

			add1.DeleteByAddressId();
		}

		/// <summary>
		/// Adds an object to the cache, flushes the cache, and makes sure we can not 
		/// retrieve the cached object
		/// </summary>
		[Test]
		public void flushTest(){
			CacheConfig.EnableUserCacheConfiguration = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 1; 
			Address.CacheConfiguration.MaxItems = 2;
			Address.CacheConfiguration.UsePopularCaching = false;

			Address.FlushCache();

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Address.FlushCache();

			bool inCache = Address.QueryCache(add1.AddressId);

			Assertion.Assert("Flush failed!", !inCache);

			add1.DeleteByAddressId();
		}
/*
		/// <summary>
		/// Tests adding an object and retrieving it from the cache after it has became stale;
		/// </summary>
		[Test]
		public void staleTest() {
			CacheConfig.EnableUserCacheConfig = false;
			Address.CacheConfiguration.Enabled = true;
			Address.CacheConfiguration.MaxLife = 1; 
			Address.CacheConfiguration.MaxItems = 5;
			Address.CacheConfiguration.UsePopularCaching = true;

			Address add1 = _dl.Address();
			PopulateMembers(add1,9);
			bool success = add1.Commit();

			Trace.WriteLine("Falling asleep for a 1 minute to test stale objects...");
			Thread.Sleep(60100); //a little more than a minute

			object obj = Address.Cache.QueryCache(add1.AddressId);
			Assertion.Assert("Stale object was not removed!", obj==null);

			add1.DeleteByAddressId();
		}*/

		/// <summary>
		/// Populate previous and deletes it using the addressid, then verifies that
		/// it is deleted. This is also necessary to delete the rowguid we specified  
		/// above or the test will fail the next time it is ran
		/// </summary>
		[Test]
		public void DeleteByAddressId() {
			Address add1 = _dl.Address(key1);
			add1.DeleteByAddressId();

			add1 = null;
			add1 = _dl.Address(key1);

			Assertion.Assert("The deleted row was populated from the database;", add1.PopulatedFromDatabase==false);
		}

		/// <summary>
		/// Populate previous and deletes it using the rowguid, then verifies that
		/// it is deleted. This is also necessary to delete the rowguid we specified  
		/// above or the test will fail the next time it is ran
		/// </summary>
		[Test]
		public void DeleteByRowguid() {
			
			Address add1 = _dl.Address(key2);
			add1.DeleteByRowguid();

			add1 = null;
			add1 = _dl.Address(key2);

			Assertion.Assert("The deleted row was populated from the database;", add1.PopulatedFromDatabase==false);
		}

		[Test]
		public void Collections() {
			//AddressCollection col = new AddressCollection();

			SqlCommand com = new SqlCommand("select top 10 * from address",new SqlConnection(_dl.ConnectionString));
			AddressCollection col = AddressCollection.GetBySqlCommand(com, _dl);

			Assertion.Assert("The collection failed to populate 10 rows.  Is the table empty?  Returned: " + col.Count, col.Count>0);
			Assertion.Assert("The collection failed to populate 10 rows.  Does the table have less than 10? Returned: " + col.Count, col.Count>=10);
			Assertion.Assert("The collection populates more than 10 rows.", col.Count<=10);
		}

		private void PopulateMembers(Address add1, int i){
			string intString = Convert.ToString(i);
			add1.AddressId = -i;

			add1.CellPhone = intString;
			add1.City = intString;
			add1.DateOfBirth = intString;
			//add1.Datetime = ?
			add1.DriverLicNum = intString;
			add1.DriverLicState = intString;
			add1.FirstName = intString;
			add1.Generation = intString;
			add1.Hmphone = intString;
			add1.LastName = intString;
			add1.MiddleName = intString;
			add1.Occupation = intString;
			add1.OtherPhone = intString;
			add1.Pager = intString;
			//add1.Rowguid = new Guid("33333333333333333333333333333312");
			add1.Rowguid = Guid.NewGuid();
			add1.SocialNum = intString;
			add1.State = intString;
			add1.StreetDirection = intString;
			add1.StreetName = intString;
			add1.StreetNumber = intString;
			add1.StreetType = intString;
			add1.Suite = intString;
			add1.TransNum = intString;
			add1.Wkcity = intString;
			add1.Wkphone = intString;
			add1.Wkplace = intString;
			add1.Wkstate = intString;
			add1.Zip = intString;
		}


	}
}

