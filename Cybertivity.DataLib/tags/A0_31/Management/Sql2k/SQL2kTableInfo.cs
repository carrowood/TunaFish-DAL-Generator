using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the IDBTableInfo interface
	/// </summary>
	[Serializable]
	public class Sql2kTableInfo : IDBTableInfo
	{
		protected string _tableName;
		protected Sql2kColumnInfoCollection _columnInfos = null;
		protected Sql2kUniqueKeyCollection _uniqueKeys = null;

		private Sql2kTableInfo() {}

		internal Sql2kTableInfo
			(string TableName, SqlConnection Connection)
		{
			if (TableName == null)
				throw new ArgumentNullException("TableName");

			this._tableName = TableName;
			this._columnInfos = new Sql2kColumnInfoCollection(TableName, Connection);
			this._uniqueKeys = new Sql2kUniqueKeyCollection(TableName, Connection);
		}

#region " Interface Implementations "
		string IDBTableInfo.TableName
		{get{return this.TableName;}}

		DBColumnInfoCollection IDBTableInfo.ColumnInfos
		{get{return this.ColumnInfos;}}

		DBUniqueKeyCollection IDBTableInfo.UniqueKeys
		 {get{return this.UniqueKeys;}}
#endregion

		public string TableName
		{get{return this._tableName;}}

		public Sql2kColumnInfoCollection ColumnInfos
		{get{return this._columnInfos;}}

		public Sql2kUniqueKeyCollection UniqueKeys
		{get{return this._uniqueKeys;}}
	}
}
