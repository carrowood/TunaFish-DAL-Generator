using System;
using System.Data;
using System.Data.SqlClient;

namespace Cybertivity.Remote.InterfaceLib {
	public interface IDBHelper{
		DataSet ExecuteDataset(string cacheName, string spName, object[] spParams);
		DataSet ExecuteDataset(string spName, object[] spParams);
		int ExecuteNonQuery(string spName, object[] spParams);
		object ExecuteScalar(string spName, object[] spParams);
	}
}
