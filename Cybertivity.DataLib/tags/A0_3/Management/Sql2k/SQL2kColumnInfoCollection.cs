using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the DBColumnInfoCollection class
	/// </summary>
	[Serializable]
	public class Sql2kColumnInfoCollection : DBColumnInfoCollection
	{
		internal Sql2kColumnInfoCollection(string TableName, SqlConnection Connection)
			: base()
		{
			SqlDataReader rdr = SimpleSqlTools.TextQueryDataReader
				("SELECT COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE, " +
				"IS_NULLABLE, COLUMN_DEFAULT, CHARACTER_MAXIMUM_LENGTH " +
				"FROM INFORMATION_SCHEMA.COLUMNS " +
				"WHERE TABLE_NAME = '" + TableName + "' " +
				"ORDER BY ORDINAL_POSITION ",
				Connection);

			if (rdr == null)
				return;

			try
			{
				while (rdr.Read())
				{
					string colName = (string)rdr["COLUMN_NAME"];
					Int16 colOrdinal = (Int16)rdr["ORDINAL_POSITION"];
					Type colDataType = SimpleSqlTools.DataType((string)rdr["DATA_TYPE"]);
					SqlDbType colSqlType = SimpleSqlTools.SqlType((string)rdr["DATA_TYPE"]);
					bool colNullable = (string)rdr["IS_NULLABLE"] == "YES" ? true : false;
					object colDefault = rdr["COLUMN_DEFAULT"];
					int colMaxLength = -1;
					if (!rdr.IsDBNull(5)){
						colMaxLength = (Int32)rdr["CHARACTER_MAXIMUM_LENGTH"];
					}

					base.Add(colName,
						new Sql2kColumnInfo(
							colName,
							colOrdinal,
							colDataType,
							colSqlType,
							colNullable,
							colDefault,
							colMaxLength));
				}
			}
			finally
			{
				rdr.Close();
				SetIdentityBits(TableName, Connection);
				SetComputedBits(TableName, Connection);
			}
		}

		internal Sql2kColumnInfoCollection
			(string TableName, string[] Columns, SqlConnection Connection)
			: base()
		{
			string colNames = "'" + string.Join("','", Columns) + "'";

			SqlDataReader rdr = SimpleSqlTools.TextQueryDataReader
				("SELECT COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE, " +
				"IS_NULLABLE, COLUMN_DEFAULT, CHARACTER_MAXIMUM_LENGTH " +
				"FROM INFORMATION_SCHEMA.COLUMNS " +
				"WHERE TABLE_NAME = '" + TableName + "' " +
				"AND COLUMN_NAME IN (" + colNames + ") " +
				"ORDER BY ORDINAL_POSITION ",
				Connection);

			if (rdr == null)
				return;

			try
			{
				Int16 colOrdinal = 0;

				while (rdr.Read())
				{
					string colName = (string)rdr["COLUMN_NAME"];
					colOrdinal++;
					Type colDataType = SimpleSqlTools.DataType((string)rdr["DATA_TYPE"]);
					SqlDbType colSqlType = SimpleSqlTools.SqlType((string)rdr["DATA_TYPE"]);
					bool colNullable = (string)rdr["IS_NULLABLE"] == "YES" ? true : false;
					object colDefault = rdr["COLUMN_DEFAULT"];
					int colMaxLength = -1;
					if (!rdr.IsDBNull(5)){
						colMaxLength = (Int32)rdr["CHARACTER_MAXIMUM_LENGTH"];
					}

					base.Add(colName,
						new Sql2kColumnInfo(
						colName,
						colOrdinal,
						colDataType,
						colSqlType,
						colNullable,
						colDefault,
						colMaxLength));
				}
			}
			finally
			{
				rdr.Close();
				SetIdentityBits(TableName, Connection);
				SetComputedBits(TableName, Connection);
			}
		}

		private void SetIdentityBits(string TableName, SqlConnection Connection){
			SqlDataReader rdr = SimpleSqlTools.TextQueryDataReader
				("sp_columns "  + TableName ,
				Connection);

			if (rdr == null)
				return;

			try {

				while (rdr.Read()) {
					string colName = (string)rdr["COLUMN_NAME"];
					Sql2kColumnInfo c = (Sql2kColumnInfo) base[colName];
					if(c!=null){
						string TypeName = (string)rdr["TYPE_NAME"];
						if(TypeName.EndsWith(" identity")){
							c.SetIdentity(true);
						}
					}
				}
			}
			finally {
				rdr.Close();
			}
		}

		private void SetComputedBits(string TableName, SqlConnection Connection){
			DBColumnInfoCollectionEnumerator e = base.GetEnumerator();
			while(e.MoveNext()){
				Sql2kColumnInfo c = (Sql2kColumnInfo) e.Value;
				SqlDataReader rdr = SimpleSqlTools.TextQueryDataReader
					("SELECT COLUMNPROPERTY( OBJECT_ID('"+TableName+"'),'"+c.Name+"','IsComputed') " ,
					Connection);
				if (rdr == null) {
					continue;
				}
				try {
					if (rdr.Read()){
						Int32 iIsComputedColumn = (Int32) rdr[0];
						bool bIsComputedColumn = Convert.ToBoolean(iIsComputedColumn);
						c.IsComputed = bIsComputedColumn;
					}
				}catch(Exception ex) {
					System.Diagnostics.Trace.WriteLine(ex.Message);
				}finally {
					rdr.Close();
				}
			}
		}


		public new virtual Sql2kColumnInfo this[String key]
		{get {return (Sql2kColumnInfo)base[key];}}
	}
}
