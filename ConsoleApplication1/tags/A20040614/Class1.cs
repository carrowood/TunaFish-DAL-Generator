using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using Cybertivity.CacheLib;
using Teletrack.Common.DataLayer.DBObjects;
using Teletrack.Common.DataLayer;

namespace ConsoleApplication1
{
	/// <summary>
	/// Summary description for Class1.
	/// </summary>
	class Class1
	{
		private static ConfigFileWatcher _configWatcher = ConfigFileWatcher.GetInstance();

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args) {
			try{
				SetupFileWatcher();

				//if ( PerformanceCounterCategory.Exists("ConsoleApplication1") ){
					//PerformanceCounterCategory.Delete("ConsoleApplication1");
				//}				
				/*
				if ( PerformanceCounterCategory.Exists("App1") ){
					PerformanceCounterCategory.Delete("App1");
				}
				if ( PerformanceCounterCategory.Exists("App1:AddressBase") ){
					PerformanceCounterCategory.Delete("App1:AddressBase");
				}
				if ( PerformanceCounterCategory.Exists("App1:BankruptcyBase") ){
					PerformanceCounterCategory.Delete("App1:BankruptcyBase");
				}
				if ( PerformanceCounterCategory.Exists("MachineDataLayerCache") ){
					PerformanceCounterCategory.Delete("MachineDataLayerCache");
				}
				if ( PerformanceCounterCategory.Exists("DataLayerCache") ){
					PerformanceCounterCategory.Delete("DataLayerCache");
				}*/
				
				//DataLayer.InitCacheMetrics(true);

				CacheConfig.EnableUserCacheConfiguration = true;
//				Address.CacheConfiguration.Enabled = true;
//				Address.CacheConfiguration.MaxLife = 10; 
//				Address.CacheConfiguration.MaxItems = 10;
//				Address.CacheConfiguration.UsePopularCaching = false;
/*
				Bankruptcy.CacheEnabled = true;
				Bankruptcy.MaxLifeOfUnusedCachedObjects = 10; 
				Bankruptcy.MaxItemsCached = 10;
				Bankruptcy.UsePopularCaching = false;
*/
				//string _connString = "server=ttdevsql1.teletrack.net;database=Teletrack;integrated security=SSPI;";
				string _connString = "server=127.0.0.1;database=Teletrack;integrated security=SSPI;";
				DataLayer _dl = new DataLayer(_connString);

				
				//this will make sure caching, metrics, etc is set up before we start the timers.
				Address add1 = _dl.Address();
				PopulateMembers(add1,9);
				bool success = add1.Commit();
				bool x = Address.QueryCache(98765432);

				DateTime start = DateTime.Now;
				for(int i=0;i<50000;i++){

					Address add2 = _dl.Address();
					PopulateMembers(add2,DateTime.Now.Second);
					success = add2.Commit();

					Address add3 = _dl.Address(10);
					Address add4 = _dl.Address(DateTime.Now.Second-5);
					Address add5 = _dl.Address(add1.AddressId);
					Address add6 = _dl.Address(add2.AddressId);

					//Console.WriteLine("Seconds: "+ DateTime.Now.Second + " Iteration: " + i);

					if(DateTime.Now.Second==30) Address.CacheConfiguration.MaxItems = 5;

					//test to see if counters reset when category is dropped/added
					
					if(DateTime.Now.Second>30){/*
						Bankruptcy b = _dl.Bankruptcy();
						PopulateMembers(b,1);
						success = b.Commit();

						Bankruptcy b3 = _dl.Bankruptcy(10);
						Bankruptcy b4 = _dl.Bankruptcy(DateTime.Now.Second-5);
						Bankruptcy b5 = _dl.Bankruptcy(b.BkrptcyId);
						Bankruptcy b6 = _dl.Bankruptcy(b.BkrptcyId);

						Bankruptcy.QueryCache(b.BkrptcyId);
						Bankruptcy.QueryCache(b.BkrptcyId);*/
					}

					Address.QueryCache(add1.AddressId);
					Address.QueryCache(add2.AddressId);

					//Thread.Sleep(1000);
					/*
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
			
									success = !Address.QueryCache(add7.AddressId);
									*/
				}
				DateTime end = DateTime.Now;
				System.TimeSpan diff1 = end.Subtract(start);
				Trace.WriteLine("Total time = " + diff1.TotalMilliseconds );

				/*
				string _connString = "server=ttdevsql1.teletrack.net;database=Teletrack;integrated security=SSPI;";
				DataLayer _dl = new DataLayer(_connString);

				CacheConfiguration.EnableUserCacheConfiguration = false;
				Address.CacheEnabled = true;
				Address.MaxLifeOfUnusedCachedObjects = 10; 
				Address.MaxItemsCached = 2;
				Address.UsePopularCaching = true;

				Address a = _dl.Address(190000065);
				Address b = _dl.Address(190000064);
			
	*/
			}catch (Exception e){
				System.Diagnostics.Trace.WriteLine(e.ToString());				
			}
		}

		private static void PopulateMembers(Address add1, int i){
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
/*
		private static void PopulateMembers( Teletrack.Common.DataLayer.DBObjects.Bankruptcy  c1, int i){
			string intString = Convert.ToString(i);
			//c1.StatusDate = DateTime.Now;
			c1.Address = intString;
			c1.Office = intString;
			c1.JudgeTrustee = intString;
			c1.ClosedDate = DateTime.Now;
			c1.CaseNum = intString;
			c1.DismissedDate = DateTime.Now;
			c1.CourtCode = intString;
			c1.Debtor = intString;
			c1.DebtorSsn = intString;
			c1.Rowguid = Guid.NewGuid();
			c1.CaseDate = DateTime.Now;
			c1.Chapter = intString;
			c1.DischargedDate = DateTime.Now;
			//c1.Status = intString;

		}
*/
		private static void SetupFileWatcher(){
			_configWatcher.Changed += new FileSystemEventHandler(OnChanged);
		}


		private static void OnChanged(object source, FileSystemEventArgs e) {
			// Specify what is done when a file is changed
			Debug.WriteLine("CacheConfig.OnChanged: Config file has changed; Reloading...");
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
	}
}
