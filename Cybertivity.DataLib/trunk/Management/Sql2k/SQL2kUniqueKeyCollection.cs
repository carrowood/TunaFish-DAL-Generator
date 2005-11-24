using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the DBUniqueKeyCollection class
	/// </summary>
	[Serializable]
	public class Sql2kUniqueKeyCollection : DBUniqueKeyCollection
	{
		internal Sql2kUniqueKeyCollection(string TableName, SqlConnection Connection)
			: base()
		{
			SqlCommand cmd = new SqlCommand();
			cmd.Connection = Connection;
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.CommandText = "sp_helpindex";
			cmd.Parameters.AddWithValue("@objname", TableName);

			try
			{
				ArrayList keys = new ArrayList(); 
				ArrayList keyTypes = new ArrayList();
				ArrayList keyColumns = new ArrayList();

				SqlDataReader rdr = cmd.ExecuteReader();

				while (rdr.Read())
				{
					bool isUnique =
						((string)rdr["index_description"]).ToLower().IndexOf("unique") >= 0;

					if (isUnique)
					{
						string keyName = (string)rdr["index_name"];
						string keyCols = (string)rdr["index_keys"];
						UniqueKeyTypeEnum keyTyp =
							((string)rdr["index_description"]).ToLower().IndexOf("primary key") >=0
							? UniqueKeyTypeEnum.PrimaryKey
							: ((string)rdr["index_description"]).ToLower().IndexOf("unique key") >=0
							? UniqueKeyTypeEnum.UniqueConstraint
							: UniqueKeyTypeEnum.UniqueIndex;

						int keyPosition = keys.Add(keyName);
						keyTypes.Insert(keyPosition, keyTyp);
						keyColumns.Insert(keyPosition, keyCols);
					}
				}

				rdr.Close();

				for (int i = 0;i < keys.Count;i++)
				{
					this.Add(keys[i], new Sql2kUniqueKey
						(TableName,
						(UniqueKeyTypeEnum)keyTypes[i],
						(string)keys[i],
						(string)keyColumns[i],
						Connection));
				}
			}
			finally
			{
				cmd.Dispose();
			}
		}

		public new virtual Sql2kUniqueKey this[Object key]
		{get {return (Sql2kUniqueKey)base[key];}}
	}
}
