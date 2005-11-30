using System;
using System.Data;
using System.Text;

using Cybertivity.CacheLib;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Basically this is just a wrapper around a dataset to enable cacheing.  It can be used to retrieve
	/// data from a remote server or locally as long as you are using a stored procedure. The stored procedure name
	/// and parameters are concatonated together to form a unique key for caching, etc.
	/// </summary>
	public class CachedDataSet : ICachedObject
	{
		private string _key = string.Empty;
		private DataSet _data = null;

        /// <summary>
        /// Creates a new instance
        /// </summary>
        /// <param name="spName">The stored procedure name that you want to execute</param>
        /// <param name="spParams">An object arrya containing the parameters for the stored procedure.</param>
        /// <param name="data">A dataset</param>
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

        /// <summary>
        /// Returns the unique key used to cache this dataset.
        /// </summary>
        /// <returns></returns>
		public object GetCacheKey(){
			return _key;
		}

        /// <summary>
        /// Returns the actual dataset.
        /// </summary>
		public DataSet DataSet{ 
			get{
				   return _data;
			   }
		}
	}
}
