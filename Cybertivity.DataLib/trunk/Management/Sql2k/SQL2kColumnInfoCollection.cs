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
			GetColumnInfo(TableName, Connection, null);
		}

		internal Sql2kColumnInfoCollection
			(string TableName, string[] Columns, SqlConnection Connection)
			: base()
		{
			GetColumnInfo(TableName, Connection, Columns);
		}

		private void GetColumnInfo(string TableName, SqlConnection Connection, string[] Columns){
			string colNames = string.Empty;

			string query = "SELECT 	COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE, IS_NULLABLE, "
				+ "COLUMN_DEFAULT, CHARACTER_MAXIMUM_LENGTH , " 
				+ "COLUMNPROPERTY( OBJECT_ID('" + TableName + "'), column_name,'IsIdentity') as 'IsIdentity',"
				+ "COLUMNPROPERTY( OBJECT_ID('" + TableName + "'), column_name,'IsComputed') as 'IsComputed',"
				+ "COLUMNPROPERTY( OBJECT_ID('" + TableName + "'), column_name,'IsRowGuidCol') as 'IsRowGuidCol'"
				+ "FROM INFORMATION_SCHEMA.COLUMNS " 
				+ "WHERE TABLE_NAME = '" + TableName + "' " ;

			if(Columns!=null){
				colNames = "'" + string.Join("','", Columns) + "'";
				query += "AND COLUMN_NAME IN (" + colNames + ") ";
			}
				
				query += "ORDER BY ORDINAL_POSITION ";
	
			SqlDataReader rdr = SimpleSqlTools.TextQueryDataReader
				(query,	Connection);

			if (rdr == null)
				return;

			try {
				Int16 colOrdinal = 0;

				while (rdr.Read()) {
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
					
					bool bIsIdentity = (string)rdr["IsIdentity"] == "1" ? true : false;
					bool bIsComputed = (string)rdr["IsComputed"] == "1" ? true : false;
					bool bIsRowGuidCol = (string)rdr["IsRowGuidCol"] == "1" ? true : false;

					Sql2kColumnInfo c = new Sql2kColumnInfo(
						colName,
						colOrdinal,
						colDataType,
						colSqlType,
						colNullable,
						colDefault,
						colMaxLength,
						bIsIdentity);

					base.Add(colName,c);

					c.IsComputed = bIsComputed;
					c.IsRowGuidCol = bIsRowGuidCol;
				}
			}
			finally {
				rdr.Close();
			}
		}

		public new virtual Sql2kColumnInfo this[String key]
		{get {return (Sql2kColumnInfo)base[key];}}
	}
}
