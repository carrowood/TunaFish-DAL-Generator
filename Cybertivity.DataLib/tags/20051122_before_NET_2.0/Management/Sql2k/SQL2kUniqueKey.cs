using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the IDBUniqueKey interface
	/// </summary>
	[Serializable]
	public class Sql2kUniqueKey : IDBUniqueKey
	{
		string _name = null;
		UniqueKeyTypeEnum _type = UniqueKeyTypeEnum.Unpecified;
		Sql2kColumnInfoCollection _columns = null;

		internal Sql2kUniqueKey
			(string TableName,
			UniqueKeyTypeEnum KeyType,
			string KeyName,
			string KeyColumns,
			SqlConnection Connection)
		{
			if (TableName == null)
				throw new ArgumentNullException("TableName");
			if (KeyName == null)
				throw new ArgumentNullException("KeyName");
			if (KeyColumns == null)
				throw new ArgumentNullException("KeyCollumns");

			if (KeyColumns.Length == 0)
				throw new ArgumentException("No column names provided.", "KeyCollumns");

			string[] cols = KeyColumns.Replace(", ", ",").Split(',');
			_columns = new Sql2kColumnInfoCollection(TableName, cols, Connection);

			_name = KeyName;
			_type = KeyType;
		}

#region " Interface Implementations "
		string IDBUniqueKey.Name
		{get{return this.Name;}}

		UniqueKeyTypeEnum IDBUniqueKey.Type
		{get{return this.Type;}}

		DBColumnInfoCollection IDBUniqueKey.Columns
		{get{return this.Columns;}}
#endregion

		public string Name
		{get{return this._name;}}

		public UniqueKeyTypeEnum Type
		{get{return this._type;}}

		public DBColumnInfoCollection Columns
		{get{return this._columns;}}
	}
}
