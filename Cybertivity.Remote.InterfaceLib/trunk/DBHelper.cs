using System;
using System.Data;
using System.Data.SqlTypes;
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
		private static bool _isConfigured = false;
		private int InstanceHash;
		#endregion Local Members

		public DBHelper(){
			InstanceHash = this.GetHashCode();
			if(!_isConfigured){
				//for running under IIS
				log4net.Config.DOMConfigurator.Configure();
				_isConfigured = true;
			}

			CacheConfig.EnableUserCacheConfiguration=true;  //we are on the server side so this is ok
			_log.Info("Created new DBHelper: " + InstanceHash.ToString());
		}

		public DataSet ExecuteDataset(string cacheName, string spName, object[] spParams){

			spParams = FixParams(spParams);
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug(InstanceHash.ToString() + ": ExecuteDataset (with cache): " + key);

			//check cache
			DataSet data = RetrieveFromCache(key, cacheName);
			if (data!=null){
				_log.Debug(InstanceHash.ToString() + ": CacheHit");
			}else{
				data = SqlHelper.ExecuteDataset(_connString,  spName, spParams);

				//add or update cache
				if(_cacheManager.GetCacheConfig(cacheName).Enabled){
					_cacheManager.Cache(cacheName, new CachedDataSet(spName, spParams, data));
				}
			}
			_log.Debug(InstanceHash.ToString() + ": Finished; Returning results");
			return data;

		}

		public DataSet ExecuteDataset(string spName, object[] spParams){
			spParams = FixParams(spParams);
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug(InstanceHash.ToString() + ": ExecuteDataset: " + key);
			return SqlHelper.ExecuteDataset(_connString,  spName, spParams);

		}

		public int ExecuteNonQuery(string spName, object[] spParams){
			spParams = FixParams(spParams);
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug(InstanceHash.ToString() + ": ExecuteNonQuery: " + key);
			return SqlHelper.ExecuteNonQuery(_connString,  spName, spParams);

		}

		public object ExecuteScalar(string spName, object[] spParams){
			spParams = FixParams(spParams);
			string key = CachedDataSet.BuildKey(spName, spParams);
			_log.Debug(InstanceHash.ToString() + ": ExecuteScalar: " + key);
			return SqlHelper.ExecuteScalar(_connString,  spName, spParams);

		}		

		//HACK: Because SQLTypes are not serializable... ;-(
		private object[] FixParams(object[] spParams){
			if (spParams==null) return spParams;
			if (spParams.Length<1) return spParams;

			object[] newParams = new object[spParams.Length];
			for(int i=0; i<spParams.Length; i++){
				object o = spParams[i];
				if(o is string){
					string s = (string) o ;
					if(s=="SqlString.Null") o = SqlString.Null;
					if(s=="SqlGuid.Null") o = SqlGuid.Null;
					if(s=="SqlByte.Null") o = SqlByte.Null;
					if(s=="SqlBinary.Null") o = SqlBinary.Null;
					if(s=="SqlInt16.Null") o = SqlInt16.Null;
					if(s=="SqlDateTime.Null") o = SqlDateTime.Null;
					if(s=="SqlSingle.Null") o = SqlSingle.Null;
					if(s=="SqlMoney.Null") o = SqlMoney.Null;
					if(s=="SqlInt32.Null") o = SqlInt32.Null;
					if(s=="SqlDouble.Null") o = SqlDouble.Null;
					if(s=="SqlDecimal.Null") o = SqlDecimal.Null;
					if(s=="SqlBinary.Null") o = SqlBinary.Null;
					if(s=="SqlDateTime.Null") o = SqlDateTime.Null;
					if(s=="SqlInt64.Null") o = SqlInt64.Null;  
					if(s=="SqlBoolean.Null") o = SqlBoolean.Null; 

				}
				newParams[i] = o;
			}
			return newParams;
		}

		private DataSet RetrieveFromCache(string key, string cacheName) {
			DataSet data = null;
			if(_cacheManager.GetCacheConfig(cacheName).Enabled){
				_log.Debug(InstanceHash.ToString() + ": Checking Cache: " + cacheName);
				ICachedObject cached = _cacheManager.QueryCache(cacheName, key);
				bool success = cached != null;
				if(success) {
					data = ((CachedDataSet) cached).DataSet;
				}
			}
			return data;
		}


		public void Dispose(){
			_log.Debug(InstanceHash.ToString() + ": Disposing DBHelper...");
		}
	}
}
