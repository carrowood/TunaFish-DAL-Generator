using System;
using System.Data;

namespace Cybertivity.Data.Management.Common
{
	/// <summary>
	/// The IDBManager interface is implemented by database managers coded for
	/// specific database platforms.  Implementation of the interface allows
	/// consumers to perform certain actions against databases without having
	/// to be concerned with which database platform the end user has
	/// decided to use.
	/// </summary>
	public interface IDBManager
	{
		string ConnectionString {get;}
		DBTableInfoCollection EnumerateTables();
		DBTableInfoCollection EnumerateTables(string[] IgnoreTables);
		IDBTableInfo GetTableInfo(string TableName);
		DBTableInfoCollection GetTableInfos();
		DBTableInfoCollection GetTableInfos(string[] Tables);
	}
}
