using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting;
using System.Text;

using Microsoft.ApplicationBlocks.Data;
using Cybertivity.CacheLib;


namespace Cybertivity.Remote.InterfaceLib {

	public class DBHelper : MarshalByRefObject, IDBHelper, IDisposable {

		#region Local Members
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private static string _connString = System.Configuration.ConfigurationSettings.AppSettings.Get("ConnectionString");
		private static CacheManager _cacheManager = CacheManager.GetInstance();
		#endregion Local Members

		public DBHelper(){
			CacheConfig.EnableUserCacheConfiguration=true;  //we are on the server side so this is ok
			_log.Info("Created new DBHelper");
		}

		public DataSet ExecuteDataset(string cacheName, string spName, object[] spParams){
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug("ExecuteDataset (with cache): " + key);

			//check cache
			DataSet data = RetrieveFromCache(cacheName, spName, spParams);
			if (data!=null){
				_log.Debug("CacheHit: " + key);
			}else{
				data = SqlHelper.ExecuteDataset(_connString,  spName, spParams);

				//add or update cache
				if(_cacheManager.GetCacheConfig(cacheName).Enabled){
					_cacheManager.Cache(cacheName, new CachedDataSet(spName, spParams, data));
				}
			}

			return data;

		}

		public DataSet ExecuteDataset(string spName, object[] spParams){
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug("ExecuteDataset: " + key);
			return SqlHelper.ExecuteDataset(_connString,  spName, spParams);

		}

		public int ExecuteNonQuery(string spName, object[] spParams){
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug("ExecuteNonQuery: " + key);
			return SqlHelper.ExecuteNonQuery(_connString,  spName, spParams);

		}

		public object ExecuteScalar(string spName, object[] spParams){
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug("ExecuteScalar: " + key);
			return SqlHelper.ExecuteScalar(_connString,  spName, spParams);

		}		

		private DataSet RetrieveFromCache(string cacheName, string spName, object[] spParams) {
			DataSet data = null;
			if(_cacheManager.GetCacheConfig(cacheName).Enabled){
				string key = CachedDataSet.BuildKey(spName, spParams);
				ICachedObject cached = _cacheManager.QueryCache(cacheName, key);
				bool success = cached != null;
				if(success) {
					data = ((CachedDataSet) cached).DataSet;
				}
			}
			return data;
		}


		public void Dispose(){
			_log.Debug("Disposing DBHelper...");
		}
	}
}
