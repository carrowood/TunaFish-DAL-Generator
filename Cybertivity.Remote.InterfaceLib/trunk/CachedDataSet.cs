using System;
using System.Data;
using System.Text;

using Cybertivity.CacheLib;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Basically this is just a wrapper around a dataset to enable cacheing.  It can be used to retrieve
	/// data from a remote server or locally as long as you are using a stored procedure. The stored procedure name
	/// and parameters are concatonated together to form a unique key.
	/// </summary>
	public class CachedDataSet : ICachedObject
	{
		private string _key = string.Empty;
		private DataSet _data = null;

		public CachedDataSet(string spName, object[] spParams, DataSet data)
		{
			_key = BuildKey(spName, spParams);
			_data = data;
		}

		/// <summary>
		/// The stored procedure name and parameters are concatonated
		/// together to form a unique key suitable use for caching.
		/// </summary>
		/// <param name="spName"></param>
		/// <param name="spParams"></param>
		/// <returns></returns>
		public static string BuildKey(string spName, object[] spParams) {
			StringBuilder sb = new StringBuilder();
			sb.Append(spName.ToUpper());
			sb.Append(" Params: ");
			foreach(object o in spParams){
				sb.Append(Convert.ToString(o).ToUpper());
				sb.Append(" | ");
			}
			return sb.ToString();
		}

		public object GetCacheKey(){
			return _key;
		}

		public DataSet DataSet{ 
			get{
				   return _data;
			   }
		}
	}
}
