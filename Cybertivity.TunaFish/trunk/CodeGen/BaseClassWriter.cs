using System;
using System.Collections;
using System.Text;
using System.IO;

using Cybertivity.TunaFish.Common;
using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.TunaFish.CodeGen
{
	/// <summary>
	/// Summary description for BaseClassWriter.
	/// </summary>
	public class BaseClassWriter
	{
		private static StringBuilder _sb;
		private static TableOptions _tableOptions = null;
		private static IDBTableInfo _table = null;
		private static string _nameSpace = null;
		private static string _outdir = null;
		private static string _dbName = null;
		private static string _tableName = null;
		private static string _baseClassName = null;
		private static string _dataClassName = null;
		private static DBColumnInfoCollection _columns =  null;
		private static bool _useCaching = true;
		private static DBUniqueKeyCollection _uniqueKeys = null;
		private static IDBUniqueKey _primaryKey = null;  //assuming theres not more than one
		private static string _storedProcText = string.Empty;



		internal static void Generate(
				string outdir, 
				TableOptions to, 
				IDBTableInfo table, 
				string namespc, 
				string dbName, 
				bool useCaching,
				string storedProcText) {
			_storedProcText = storedProcText;
			_tableOptions = to;
			_table = table;
			_nameSpace = namespc;
			_outdir = outdir;
			_dbName = dbName;
			_baseClassName = _tableOptions.ClassName + "Base";
			_dataClassName = _tableOptions.ClassName + "Data";
			_tableName = _tableOptions.Name;
			_columns =  table.ColumnInfos;
			_uniqueKeys = _table.UniqueKeys;
			_primaryKey = CodeGenerationManager.FindPrimaryKey(_uniqueKeys);
			if(!CodeGenerationManager.HasPrimaryOrUniqueKey(_uniqueKeys)){
				_useCaching = false;
			}else{
				_useCaching = useCaching;
			}
			_sb = new StringBuilder();
			BuildContents();
			WriteContentsToFile();
		}

		private static void WriteContentsToFile() {
			FileStream fs = new FileStream(_outdir + _baseClassName + ".cs",
				FileMode.Create, FileAccess.Write, FileShare.None);

			StreamWriter sw = new StreamWriter(fs);
			sw.Write(_sb.ToString());
			sw.Close();
			fs.Close();
		}

		private static void BuildCommitMethod(){
			if(_primaryKey != null){
				IDictionaryEnumerator enumColumns = _columns.GetEnumerator();

				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Updates or inserts this data class to the database.  It is also\r\n");
				_sb.Append("		/// added to the cache if caching is enabled. If this is\r\n");
				_sb.Append("		/// a non-persistable object, it immediately returns false;\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		/// <returns>True if exactly 1 row was affected</returns>\r\n");
				_sb.Append("		public Boolean Commit() {\r\n");
				_sb.Append("			bool bRecordReturned = false;\r\n");
				_sb.Append("			if( ! _bIsPersistable) return false;\r\n");
				_sb.Append("			if (this._data == null)\r\n");
				_sb.Append("				this._data = new " + _dataClassName + "();\r\n");
				_sb.Append("			\r\n");
				_sb.Append("			while ((this._conn.State &\r\n");
				_sb.Append("				(ConnectionState.Executing\r\n");
				_sb.Append("				| ConnectionState.Connecting\r\n");
				_sb.Append("				| ConnectionState.Fetching)) != 0) {}\r\n");
				_sb.Append("			\r\n");
				_sb.Append("			if (this._conn.State != ConnectionState.Open)\r\n");
				_sb.Append("				this._conn.Open();\r\n");
				_sb.Append("			\r\n");
				_sb.Append("			int rowsAffected = 0;\r\n");
				_sb.Append("			try{\r\n");
				_sb.Append("				using (SqlCommand cmd = this._conn.CreateCommand()) {\r\n");
				_sb.Append("					cmd.CommandType = CommandType.StoredProcedure;\r\n");
				_sb.Append("					if(_bPopulatedFromDB){\r\n");
				_sb.Append("						cmd.CommandText = \"" + _storedProcText + _tableOptions.ClassName + "_update\";\r\n");

				_sb.Append("					}else{\r\n");
				_sb.Append("						cmd.CommandText = \"" + _storedProcText + _tableOptions.ClassName + "_insert\";			\r\n");
				_sb.Append("					}\r\n");

				enumColumns.Reset();
				while(enumColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
					_sb.Append("					cmd.Parameters.Add(\"@" + StringUtils.DBTableNameToTitleCase(c.Name) 
						+ "\", this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ");\r\n");
				}

				_sb.Append("\r\n");
				_sb.Append("					if(_bPopulatedFromDB){ //was an update\r\n");
				_sb.Append("						rowsAffected =  cmd.ExecuteNonQuery();\r\n");
				_sb.Append("					}else{ //was an insert\r\n");
				_sb.Append("						SqlDataReader rdr = cmd.ExecuteReader();\r\n");
				_sb.Append("						try{\r\n");
				_sb.Append("							//set new values from db\r\n");
				_sb.Append("							if (rdr.Read()) {\r\n");
				_sb.Append("								PopulateFromReader(rdr);\r\n");
				_sb.Append("								bRecordReturned = true;\r\n");
				_sb.Append("							}\r\n");
				_sb.Append("						}finally {\r\n");
				_sb.Append("							rdr.Close();\r\n");
				_sb.Append("						}\r\n");
				_sb.Append("					}\r\n");
				_sb.Append("				}\r\n");
				_sb.Append("			}finally{\r\n");
				_sb.Append("				this._conn.Close();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("\r\n");
				_sb.Append("			if(_cacheManager.GetEnabled(_cacheType)){\r\n");

				_sb.Append("				_cacheManager.Cache(");
				//loop keys in primary key
				IDictionaryEnumerator enumPrimaryKeyColumns = _primaryKey.Columns.GetEnumerator();
				int tmpCounter = 0;
				while(enumPrimaryKeyColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
					if(tmpCounter>0) _sb.Append(" + ");
					_sb.Append("Convert.ToString(this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ")");
					tmpCounter++;
				} 
				_sb.Append(", _data);\r\n");
				_sb.Append("			}\r\n");

				_sb.Append("\r\n");
				_sb.Append("			if(_bPopulatedFromDB && rowsAffected==1){\r\n");
				_sb.Append("				//the update passed\r\n");
				_sb.Append("\r\n");
				_sb.Append("				//force an update instead of insert next time commit is called\r\n");
				_sb.Append("				_bPopulatedFromDB = true;\r\n");
				_sb.Append("				return true;\r\n");
				_sb.Append("			}else if(_bPopulatedFromDB && rowsAffected==0){\r\n");
				_sb.Append("				//the update failed\r\n");
				_sb.Append("				return false;\r\n");
				_sb.Append("			}else if( ! _bPopulatedFromDB && ! bRecordReturned){\r\n");
				_sb.Append("				//the insert failed \r\n");
				_sb.Append("				return false;\r\n");
				_sb.Append("			}else{\r\n");
				_sb.Append("				//the insert passed\r\n");
				_sb.Append("\r\n");
				_sb.Append("				//force an update instead of insert next time commit is called\r\n");
				_sb.Append("				_bPopulatedFromDB = true;\r\n");
				_sb.Append("\r\n");
				_sb.Append("				return true;\r\n");
				_sb.Append("				\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
			}

		}

		/// <summary>
		/// For every unique key, build a populate method
		/// </summary>
		private static void BuildPopulateMethods(){
			if(_primaryKey != null){
				IDictionaryEnumerator enumUniqueKeys = _uniqueKeys.GetEnumerator();
				IDictionaryEnumerator enumPrimaryKeyColumns = _primaryKey.Columns.GetEnumerator();
				while(enumUniqueKeys.MoveNext()){
					IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;

					if(k!=null){
						if(k.Type != UniqueKeyTypeEnum.Unpecified){
							string name = StringUtils.DBTableNameToTitleCase(k.Name);
							string keyNameFromColumns = string.Empty;
							IDictionaryEnumerator enumKeyColumns = k.Columns.GetEnumerator();

							//first, get the key name
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								keyNameFromColumns = keyNameFromColumns + StringUtils.DBTableNameToTitleCase(c.Name);
							}

							_sb.Append("\r\n");
							_sb.Append("		/// <summary>\r\n");
							_sb.Append("		/// Populates this data class from the database or cache.  If this is\r\n");
							_sb.Append("		/// a non-persistable object, it immediately returns false;  If it is populated\r\n");
							_sb.Append("		/// and caching is enabled, it will be added.\r\n");
							_sb.Append("		/// </summary>\r\n");

							//add a param for each column of this unique key
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("		/// <param name=\"l" + StringUtils.DBTableNameToTitleCase(c.Name) + "\"></param>\r\n");
							}

							_sb.Append("		/// <returns>True if it was populated from cache or the DB.  False indicates\r\n");
							_sb.Append("		/// that it is a new, unpopulated object.</returns>\r\n");

							_sb.Append("		protected Boolean Populate");
							if(k.Type != UniqueKeyTypeEnum.PrimaryKey) _sb.Append("By" + keyNameFromColumns);
							_sb.Append("(");
							enumKeyColumns.Reset();
							int tmpCounter = 0;
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								if(tmpCounter>0) _sb.Append(", ");
								_sb.Append(CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) +
									" l" + StringUtils.DBTableNameToTitleCase(c.Name) );
								tmpCounter++;
							}
							_sb.Append(") {\r\n");

							_sb.Append("			if( ! _bIsPersistable) return false;\r\n");
							_sb.Append("			bool bSuccess = false;\r\n");							

							if(k.Type == UniqueKeyTypeEnum.PrimaryKey){
								_sb.Append("\r\n");
								_sb.Append("			//check cache\r\n");
								_sb.Append("			bSuccess = PopulateFromCache(");
								//loop keys in primary key
								enumPrimaryKeyColumns.Reset();
								tmpCounter = 0;
								while(enumPrimaryKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
									if(tmpCounter>0) _sb.Append(", ");
									_sb.Append("l"+StringUtils.DBTableNameToTitleCase(c.Name));
									tmpCounter++;
								}
								_sb.Append(");\r\n");

								_sb.Append("			if (bSuccess){\r\n");
								_sb.Append("				return bSuccess;\r\n");
								_sb.Append("			}\r\n");
								_sb.Append("\r\n");
								_sb.Append("			//not cached so try the database\r\n");
							}
							_sb.Append("			if (this._data == null)\r\n");
							_sb.Append("				this._data = new " + _dataClassName + "();\r\n");
							_sb.Append("			\r\n");
							_sb.Append("			while ((this._conn.State &\r\n");
							_sb.Append("				(ConnectionState.Executing\r\n");
							_sb.Append("				| ConnectionState.Connecting\r\n");
							_sb.Append("				| ConnectionState.Fetching)) != 0) {}\r\n");
							_sb.Append("			\r\n");
							_sb.Append("			if (this._conn.State != ConnectionState.Open)\r\n");
							_sb.Append("				this._conn.Open();\r\n");
							_sb.Append("			\r\n");
							_sb.Append("			using (SqlCommand cmd = this._conn.CreateCommand()) {\r\n");
							_sb.Append("				cmd.CommandType = CommandType.StoredProcedure;\r\n");
							_sb.Append("				//Unique Key "+ k.Name +"\r\n");
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("				cmd.Parameters.Add(\"@" + StringUtils.DBTableNameToTitleCase(c.Name) 
									+ "\", l" + StringUtils.DBTableNameToTitleCase(c.Name) + ");\r\n");
							}

							_sb.Append("			\r\n");
							_sb.Append("				cmd.CommandText = \"" + _storedProcText + _tableOptions.ClassName 
								+ "_get_by_" + keyNameFromColumns + "\";\r\n");
							_sb.Append("				SqlDataReader rdr = cmd.ExecuteReader();\r\n");
							_sb.Append("			\r\n");
							_sb.Append("				try {\r\n");
							_sb.Append("					if (rdr.Read()) {\r\n");
							_sb.Append("						PopulateFromReader(rdr);\r\n");
							_sb.Append("\r\n");
							_sb.Append("						bSuccess = true;\r\n");
							_sb.Append("\r\n");
							_sb.Append("						//make sure Commit does an update instead of insert\r\n");
							_sb.Append("						_bPopulatedFromDB = true;\r\n");
							_sb.Append("\r\n");
							if(_primaryKey!=null){
								_sb.Append("						//add or update cache\r\n");

								_sb.Append("						if(_cacheManager.GetEnabled(_cacheType)){\r\n");
								_sb.Append("							_cacheManager.Cache(");
								//loop keys in primary key
								enumPrimaryKeyColumns.Reset();
								tmpCounter = 0;
								while(enumPrimaryKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
									if(tmpCounter>0) _sb.Append(" + ");
									_sb.Append("Convert.ToString(_data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value)");
									tmpCounter++;
								}
								_sb.Append(", _data);\r\n");

								_sb.Append("						}\r\n");
							}
							_sb.Append("					}else {\r\n");
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("						" + c.DataType.Name  
									+ " l_" + StringUtils.DBTableNameToTitleCase(c.Name) + " = this._data." 
									+ StringUtils.DBTableNameToTitleCase(c.Name) + ";\r\n");

							}

							_sb.Append("			\r\n");
							_sb.Append("						this._data = new " + _dataClassName + "();\r\n");
							_sb.Append("			\r\n");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("						this._data." 
									+ StringUtils.DBTableNameToTitleCase(c.Name) 
									+ " = l_" + StringUtils.DBTableNameToTitleCase(c.Name) + ";\r\n");
							}
							
							_sb.Append("\r\n");
							_sb.Append("						bSuccess = false;\r\n");
							_sb.Append("					}\r\n");
							_sb.Append("				}\r\n");
							_sb.Append("				finally {\r\n");
							_sb.Append("					rdr.Close();\r\n");
							_sb.Append("					this._conn.Close();\r\n");
							_sb.Append("				}\r\n");
							_sb.Append("			}\r\n");
							_sb.Append("			\r\n");
							_sb.Append("			return bSuccess;\r\n");
							_sb.Append("		}\r\n");
							_sb.Append("\r\n");
			
						}
					}
				}
			}
		}

		/// <summary>
		/// For every column that equates to a native value type, create a SetNull method
		/// </summary>
		private static void BuildSetNullMethods(){
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if(c.DataType.Name!="SqlString"){
					string s = StringUtils.DBTableNameToTitleCase(c.Name);

					_sb.Append("\r\n");
					_sb.Append("		/// <summary>\r\n");
					_sb.Append("		/// Sets the " + s + " value to null\r\n");
					_sb.Append("		/// </summary>\r\n");
					_sb.Append("		public void Set" + s + "Null() {\r\n");
					_sb.Append("			this._data." + s + " = " 
						+ c.DataType.Name + ".Null;\r\n");
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
				}
			}
		}

		/// <summary>
		/// For every column that equates to a native value type, create a IsNull method
		/// </summary>
		private static void BuildIsNullMethods(){
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				//I was not doing this for char, varchar, etc, but it confised people.
				//Even though you should be able to tell if a string is null without this method
				//I decided to leave it in for strings to be consistent.
				//if(c.DataType.Name!="SqlString"){
					string s = StringUtils.DBTableNameToTitleCase(c.Name);
					_sb.Append("\r\n");
					_sb.Append("		/// <summary>\r\n");
					_sb.Append("		/// Gets whether the " + s + " value is null\r\n");
					_sb.Append("		/// </summary>\r\n");
					_sb.Append("		public bool " + s + "IsNull() {\r\n");
					_sb.Append("			return this._data." + s + ".IsNull;\r\n");
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
				//}
			}
		}





		/// <summary>
		/// For every unique key that is NOT the primary key, build a GetByUNIQUEKEY method
		/// </summary>
		private static void BuildGetByMethods(){
			if(_primaryKey != null){
				IDictionaryEnumerator enumUniqueKeys = _uniqueKeys.GetEnumerator();
				while(enumUniqueKeys.MoveNext()){
					IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;

					if(k!=null){
						if(k.Type != UniqueKeyTypeEnum.PrimaryKey & k.Type != UniqueKeyTypeEnum.Unpecified){
							string name = StringUtils.DBTableNameToTitleCase(k.Name);
							string keyNameFromColumns = string.Empty;
							IDictionaryEnumerator enumKeyColumns = k.Columns.GetEnumerator();

							//first, get the key name
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								keyNameFromColumns = keyNameFromColumns + StringUtils.DBTableNameToTitleCase(c.Name);
							}

							_sb.Append("		/// <summary>\r\n");
							_sb.Append("		/// Attempts to return a new " + _tableOptions.ClassName + " Object using the parameters \r\n");
							_sb.Append("		/// specified.  These parameters correspond to a unique key in the database\r\n");
							_sb.Append("		/// </summary>\r\n");
							_sb.Append("		/// <param name=\"DataLayer\"></param>\r\n");

							//add a param for each column of this unique key
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("		/// <param name=\"" + StringUtils.DBTableNameToTitleCase(c.Name) + "\"></param>\r\n");
							}
						
							_sb.Append("		/// <returns>A new " + _tableOptions.ClassName + " instance</returns>\r\n");
							_sb.Append("		public static " + _tableOptions.ClassName + " GetBy" + keyNameFromColumns 
								+ "(DataLayer DataLayer");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append(", " + CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) 
									+ " " + StringUtils.DBTableNameToTitleCase(c.Name) );
							}
							_sb.Append(") {\r\n");
							_sb.Append("			return GetBy" + keyNameFromColumns + " (DataLayer.Connection");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append(", " + StringUtils.DBTableNameToTitleCase(c.Name) );
							}
							_sb.Append(");\r\n");
							_sb.Append("		}\r\n");
							_sb.Append("\r\n");
							_sb.Append("		/// <summary>\r\n");
							_sb.Append("		/// Attempts to return a new " + _tableOptions.ClassName + " Object using the parameters \r\n");
							_sb.Append("		/// specified.  These parameters correspond to a unique key in the database\r\n");
							_sb.Append("		/// </summary>\r\n");
							_sb.Append("		/// <param name=\"Connection\"></param>\r\n");

							//add a param for each column of this unique key
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("		/// <param name=\"" + StringUtils.DBTableNameToTitleCase(c.Name) + "\"></param>\r\n");
							}
							_sb.Append("		/// <returns>A new " + _tableOptions.ClassName + " instance</returns>\r\n");
							_sb.Append("		public static " + _tableOptions.ClassName 
								+ " GetBy" + keyNameFromColumns + "(SqlConnection Connection");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append(", " + CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) 
									+ " " + StringUtils.DBTableNameToTitleCase(c.Name) );
							}
							_sb.Append(") {\r\n");
							_sb.Append("			try{\r\n");
							_sb.Append("				using (SqlCommand cmd = Connection.CreateCommand()) {\r\n");
							_sb.Append("\r\n");
							_sb.Append("					while ((Connection.State &\r\n");
							_sb.Append("						(ConnectionState.Executing\r\n");
							_sb.Append("						| ConnectionState.Connecting\r\n");
							_sb.Append("						| ConnectionState.Fetching)) != 0) {}\r\n");
							_sb.Append("			\r\n");
							_sb.Append("					if (Connection.State != ConnectionState.Open)\r\n");
							_sb.Append("						Connection.Open();\r\n");
							_sb.Append("\r\n");
							_sb.Append("					cmd.CommandType = CommandType.StoredProcedure;\r\n");
							_sb.Append("					cmd.CommandText = \"" + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "\";\r\n");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("					cmd.Parameters.Add(\"@" + StringUtils.DBTableNameToTitleCase(c.Name) + "\", " 
									+ StringUtils.DBTableNameToTitleCase(c.Name) + ");\r\n");
							}
							_sb.Append("			\r\n");
							_sb.Append("					SqlDataReader rdr = cmd.ExecuteReader();\r\n");
							_sb.Append("					if (rdr.Read()) {\r\n");

							//loop keys in primary key
							IDictionaryEnumerator enumPrimaryKeyColumns = _primaryKey.Columns.GetEnumerator();
							while(enumPrimaryKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
								_sb.Append("						" + CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name)
									+ " " + StringUtils.DBTableNameToTitleCase(c.Name) 
									+ "Temp = rdr.Get" 
									+ CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) 
									+ "(rdr.GetOrdinal(\""+ c.Name +"\"));\r\n");
							}

							_sb.Append("						rdr.Close();\r\n");
							_sb.Append("						return new " + _tableOptions.ClassName + "(Connection");

							enumPrimaryKeyColumns.Reset();
							while(enumPrimaryKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
								_sb.Append(", " + StringUtils.DBTableNameToTitleCase(c.Name) + "Temp");
							}
							
							_sb.Append(");\r\n");

							_sb.Append("					}\r\n");
							_sb.Append("					else\r\n");
							_sb.Append("						return null;\r\n");
							_sb.Append("				}\r\n");
							_sb.Append("			}finally{\r\n");
							_sb.Append("				Connection.Close();\r\n");
							_sb.Append("			}\r\n");
							_sb.Append("		}\r\n\r\n");
						}
					}
				}
			}
		}
		

		private static void BuildPopulateFromReaderMethod(){
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();

			_sb.Append("		private void PopulateFromReader(SqlDataReader rdr){\r\n");

			enumColumns.Reset();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				_sb.Append("			this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " =\r\n");
				_sb.Append("				rdr.Get" + c.DataType.Name + "(rdr.GetOrdinal(\"" + c.Name + "\"));\r\n");
			}
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
		}

		private static void BuildDeleteByMethods(){
			if(_primaryKey != null){
				IDictionaryEnumerator enumUniqueKeys = _uniqueKeys.GetEnumerator();
				while(enumUniqueKeys.MoveNext()){
					IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;

					if(k!=null){
						if(k.Type != UniqueKeyTypeEnum.Unpecified){
							string name = StringUtils.DBTableNameToTitleCase(k.Name);
							string keyNameFromColumns = string.Empty;
							IDictionaryEnumerator enumKeyColumns = k.Columns.GetEnumerator();

							//first, get the key name
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								keyNameFromColumns = keyNameFromColumns + StringUtils.DBTableNameToTitleCase(c.Name);
							}

							_sb.Append("\r\n");
							_sb.Append("		/// <summary>\r\n");
							_sb.Append("		/// Deletes the row with a matching value. If this is\r\n");
							_sb.Append("		/// a non-persistable object, it immediately returns false;\r\n");
							_sb.Append("		/// </summary>\r\n");
							_sb.Append("		/// <returns>True if exactly 1 row was affected</returns>\r\n");

							_sb.Append("		public Boolean DeleteBy" + keyNameFromColumns  + "() {\r\n");
							_sb.Append("			if( ! _bIsPersistable) return false;\r\n");
							_sb.Append("			if (this._data == null)\r\n");
							_sb.Append("				this._data = new " + _dataClassName + "();\r\n");
							_sb.Append("\r\n");
							_sb.Append("			try{\r\n");
							_sb.Append("				while ((this._conn.State &\r\n");
							_sb.Append("					(ConnectionState.Executing\r\n");
							_sb.Append("					| ConnectionState.Connecting\r\n");
							_sb.Append("					| ConnectionState.Fetching)) != 0) {}\r\n");
							_sb.Append("			\r\n");
							_sb.Append("				if (this._conn.State != ConnectionState.Open)\r\n");
							_sb.Append("					this._conn.Open();\r\n");
							_sb.Append("			\r\n");
							_sb.Append("				int rowsAffected = 0;\r\n");
							_sb.Append("			\r\n");
							_sb.Append("				using (SqlCommand cmd = this._conn.CreateCommand()) {\r\n");
							_sb.Append("					cmd.CommandType = CommandType.StoredProcedure;\r\n");

							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("					cmd.Parameters.Add(\"@" + StringUtils.DBTableNameToTitleCase(c.Name) + "\", this._data." 
									+ StringUtils.DBTableNameToTitleCase(c.Name) + ");\r\n");
							}

							_sb.Append("					cmd.CommandText = \"" + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "\";\r\n");
							_sb.Append("			\r\n");
							_sb.Append("					rowsAffected =  cmd.ExecuteNonQuery();\r\n");
							_sb.Append("				}\r\n");
							_sb.Append("			\r\n");
							_sb.Append("				//this forces commit to do an insert again instead of delete\r\n");
							_sb.Append("				_bPopulatedFromDB = false;\r\n");
							_sb.Append("\r\n");
							_sb.Append("				//remove from cache\r\n");
							_sb.Append("				if(_cacheManager.GetEnabled(_cacheType)){\r\n");

							_sb.Append("					_cacheManager.RemoveFromCache(_cacheType, ");
							//loop keys in primary key
							IDictionaryEnumerator enumPrimaryKeyColumns = _primaryKey.Columns.GetEnumerator();
							int tmpCounter = 0;
							while(enumPrimaryKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
								if(tmpCounter>0) _sb.Append(" + ");
								_sb.Append("Convert.ToString(_data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value)");
								tmpCounter++;
							}
							_sb.Append(");\r\n");


							_sb.Append("				}\r\n");
							_sb.Append("\r\n");
							_sb.Append("				if(rowsAffected==1){\r\n");
							_sb.Append("					return true;\r\n");
							_sb.Append("				}else{\r\n");
							_sb.Append("					return false;\r\n");
							_sb.Append("				}\r\n");
							_sb.Append("			}finally{\r\n");
							_sb.Append("				this._conn.Close();\r\n");
							_sb.Append("			}\r\n");
							_sb.Append("		}\r\n");
							_sb.Append("\r\n");
						}
					}
				}
			}
		}

		private static void BuildGetCacheKeyMethod(){
			if(_primaryKey!=null){
				_sb.Append("			/// <summary>\r\n");
				_sb.Append("			/// Returns the name of the class for whom it is storing config information\r\n");
				_sb.Append("			/// </summary>\r\n");
				_sb.Append("			/// <returns></returns>\r\n");
				_sb.Append("			public object GetCacheKey(){\r\n");

				_sb.Append("				return ");
				//loop keys in primary key
				IDictionaryEnumerator enumPrimaryKeyColumns = _primaryKey.Columns.GetEnumerator();
				int tmpCounter = 0;
				while(enumPrimaryKeyColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPrimaryKeyColumns.Value;
					if(tmpCounter>0) _sb.Append(" + ");
					_sb.Append("Convert.ToString(" + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value)");
					tmpCounter++;
				}
				_sb.Append(" ;\r\n");

				//_sb.Append("				return Convert.ToString(AddressId.Value) ;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("\r\n");
			}
		}

		private static void BuildPropertyForEachColumn(){

			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;

				bool isComputed = false;
				if(c is Sql2kColumnInfo){
					Sql2kColumnInfo sql2kc = (Sql2kColumnInfo)c;
					isComputed = sql2kc.IsComputed;
				}
				_sb.Append("		/// <summary>\r\n");
				if(isComputed){					
					_sb.Append("		/// Gets a value representing this computed column \"\r\n");
				}else{
					_sb.Append("		/// Gets or sets a value representing the database column \"\r\n");
				}
				_sb.Append("		/// " + c.Name + "\" in the " + _table.TableName + " table.\r\n");
				_sb.Append("		/// </summary>\r\n");
				if(c.DataType.Name=="SqlString"){
					_sb.Append("		public String " + StringUtils.DBTableNameToTitleCase(c.Name) + " {\r\n");
					_sb.Append("			get {\r\n");
					_sb.Append("				if (this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".IsNull)\r\n");
					_sb.Append("					return null;\r\n");
					_sb.Append("				else\r\n");
					_sb.Append("					return this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value;\r\n");
					_sb.Append("			}\r\n");
					if(!isComputed){
						_sb.Append("			set {\r\n");
						_sb.Append("				if (value == null)\r\n");
						_sb.Append("					this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = SqlString.Null;\r\n");
						_sb.Append("				else\r\n");
						_sb.Append("					this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = new SqlString(value);\r\n");
						_sb.Append("			}\r\n");
					}
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
					

					_sb.Append("\r\n");
				
				}else if(c.DataType.Name=="SqlGuid"){
					_sb.Append("		public Guid " + StringUtils.DBTableNameToTitleCase(c.Name) + " {\r\n");
					_sb.Append("			get {\r\n");
					//_sb.Append("				if(this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".IsNull)\r\n");
					//_sb.Append("					return new Guid(\"00000000000000000000000000000000\");\r\n");
					//_sb.Append("				else\r\n");
					_sb.Append("				return this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value;\r\n");
					//_sb.Append("				\r\n");
					_sb.Append("			}\r\n");
					if(!isComputed){
						_sb.Append("			set {\r\n");
						_sb.Append("				this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = new SqlGuid(value);\r\n");
						_sb.Append("			}\r\n");
					}
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
				}else if(c.DataType.Name=="SqlDateTime"){
					_sb.Append("		public DateTime " + StringUtils.DBTableNameToTitleCase(c.Name) + " {\r\n");
					_sb.Append("			get {\r\n");
					//_sb.Append("				if (this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".IsNull)\r\n");
					//_sb.Append("					return " + StringUtils.DBTableNameToTitleCase(c.Name) + ".Now;\r\n");
					//_sb.Append("				else\r\n");
					_sb.Append("				return this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value;\r\n");
					_sb.Append("			}\r\n");
					if(!isComputed){
						_sb.Append("			set {\r\n");
						_sb.Append("				if(value.Ticks < SqlDateTime.MinValue.TimeTicks || value.Ticks < SqlDateTime.MaxValue.TimeTicks){\r\n");
						_sb.Append("					this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = SqlDateTime.Null;\r\n");
						_sb.Append("				}else{\r\n");
						_sb.Append("					this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = new SqlDateTime(value);\r\n");
						_sb.Append("				}\r\n");
						_sb.Append("			}\r\n");
					}
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
				}else if(c.DataType.Name=="SqlInt16" || c.DataType.Name=="SqlInt32" || c.DataType.Name=="SqlInt64"
					|| c.DataType.Name=="SqlByte" || c.DataType.Name=="SqlDecimal" || c.DataType.Name=="SqlMoney"
					|| c.DataType.Name=="SqlSingle" || c.DataType.Name=="SqlDouble"  || c.DataType.Name=="SqlBinary" 
					|| c.DataType.Name=="SqlBoolean" ){
					_sb.Append("		public "+CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name)+" " + StringUtils.DBTableNameToTitleCase(c.Name) + " {\r\n");
					_sb.Append("			get {\r\n");
					//_sb.Append("				if(this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".IsNull){\r\n");
					//_sb.Append("					return -1;\r\n");
					//_sb.Append("				}else{\r\n");
					_sb.Append("					return this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Value;\r\n");
					//_sb.Append("				}\r\n");
					_sb.Append("			}\r\n");
					if(!isComputed){
						_sb.Append("			set {\r\n");
						//_sb.Append("				//if(! _bPopulatedFromDB)					\r\n");
						_sb.Append("				this._data." + StringUtils.DBTableNameToTitleCase(c.Name) + " = new " + c.DataType.Name + "(value);\r\n");
						_sb.Append("			}\r\n");
					}
					_sb.Append("		}\r\n");
					_sb.Append("\r\n");
				}
			}
		}

		private static void BuildInnerClassLocalMembers(){
			_sb.Append("			#region Local Members\r\n");
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				_sb.Append("			private " + c.DataType.Name + " _" + StringUtils.DBTableNameToTitleCase(c.Name) + " = " + c.DataType.Name + ".Null;\r\n");
			}
			_sb.Append("			#endregion Local Members\r\n");
		}

		private static void BuildInnerClassProperties(){
			_sb.Append("			#region Properties\r\n");
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				_sb.Append("			internal " + c.DataType.Name + " " + StringUtils.DBTableNameToTitleCase(c.Name) + " {\r\n");
				_sb.Append("				get {\r\n");
				_sb.Append("					return this._" + StringUtils.DBTableNameToTitleCase(c.Name) + ";\r\n");
				_sb.Append("				}\r\n");
				_sb.Append("				set {\r\n");
				_sb.Append("					this._" + StringUtils.DBTableNameToTitleCase(c.Name) + " = value;\r\n");
				_sb.Append("				}\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("\r\n");
			}
			_sb.Append("			#endregion Properties\r\n");
			_sb.Append("\r\n");
		}

		private static void BuildContents() {
			DateTime now = DateTime.Now;
			_sb.Append("//***********************************************************\r\n");
			_sb.Append("//           THIS FILE WAS GENERATED BY A TOOL\r\n");
			_sb.Append("//           (Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
			_sb.Append("// \r\n");
			_sb.Append("// Filename: " + _baseClassName + "\r\n");
			_sb.Append("// Generated at: " + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
			_sb.Append("//***********************************************************\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("using System;\r\n");
			_sb.Append("using System.Data;\r\n");
			_sb.Append("using System.Data.SqlClient;\r\n");
			_sb.Append("using System.Data.SqlTypes;\r\n");
			_sb.Append("using Cybertivity.CacheLib;\r\n");
			_sb.Append("using " + _nameSpace + ";\r\n");
			_sb.Append("\r\n");
			_sb.Append("namespace " + _nameSpace + ".DBObjects.BaseClasses { \r\n");
			_sb.Append("	/// <summary>\r\n");
			_sb.Append("	/// Base class for manipulating data from/for the " + _tableName + " table\r\n");
			_sb.Append("	/// on the " + _dbName + " database.\r\n");
			_sb.Append("	/// \r\n");
			_sb.Append("	/// </summary>\r\n");
			_sb.Append("	public abstract class " + _baseClassName + " {\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#region Local Members\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// A connection to the database that contains the table that this class represents\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		protected internal SqlConnection _conn = null;\r\n");
			_sb.Append("		private " + _dataClassName + " _data = new " + _dataClassName + "();\r\n");
			if(_primaryKey!=null){
				_sb.Append("		private static CacheManager _cacheManager = CacheManager.GetInstance();\r\n");
				_sb.Append("		private static CacheConfiguration _cacheProps = null;\r\n");
				_sb.Append("		private static bool _cacheInitialized = false;\r\n");
			}
			if(_primaryKey!=null)
				_sb.Append("		private bool _bIsPersistable = true;  //can de saved to db;\r\n");
			_sb.Append("		private bool _bPopulatedFromDB = false;\r\n");
			if(_primaryKey!=null){
				_sb.Append("		//the next var is used to get the correct cache from the cache manager in static methods\r\n");
				_sb.Append("		private static "+_dataClassName+" _cacheType = new "+_dataClassName+"();\r\n");
			}
			_sb.Append("		#endregion Local Members\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#region Constructors\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Creates a " + _baseClassName + " object to use without a database\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		protected " + _baseClassName + "() {\r\n");
			if(_primaryKey!=null){
				_sb.Append("			InitCacheConfiguration();\r\n");
			}
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Creates a " + _baseClassName + " object to use with a database\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		protected " + _baseClassName + "(SqlConnection Connection) {\r\n");
			_sb.Append("			this._conn = Connection;\r\n");
			if(_primaryKey!=null){
				_sb.Append("			InitCacheConfiguration();\r\n");
			}
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#endregion Constructors\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#region Methods\r\n");
			_sb.Append("\r\n");


			BuildGetByMethods();

			if(_primaryKey!=null){
				_sb.Append("\r\n");
				_sb.Append("		private static void InitCacheConfiguration(){\r\n");
				_sb.Append("			if( ! _cacheInitialized ){\r\n");
				_sb.Append("				_cacheProps = CacheConfiguration.GetInstance(\"" + _tableOptions.ClassName + "\");\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("				_cacheInitialized = true;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		private static void SetCacheConfiguration(){\r\n");
				_sb.Append("			if(_cacheProps !=null){\r\n");
				_sb.Append("				_cacheManager.SetEnabled(_cacheType,_cacheProps.Enabled);\r\n");
				_sb.Append("				_cacheManager.SetUsePopularCaching(_cacheType,_cacheProps.UsePopularCaching);\r\n");
				_sb.Append("				_cacheManager.SetMaxItems(_cacheType,_cacheProps.MaxItems);\r\n");
				_sb.Append("				_cacheManager.SetUnusedThreshold(_cacheType,_cacheProps.UnusedThreshold);\r\n");
				_sb.Append("				_cacheManager.SetMaxLife(_cacheType,_cacheProps.MaxLife);\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
			}


			BuildSetNullMethods();

			BuildIsNullMethods();

			BuildPopulateMethods();

			BuildCommitMethod();

			BuildPopulateFromReaderMethod();

			BuildDeleteByMethods();

			/*
						_sb.Append("		protected void CreateNewForInsert(){\r\n");
						_sb.Append("			if (this._data == null)\r\n");
						_sb.Append("				this._data = new " + _dataClassName + "();\r\n");
						_sb.Append("		}\r\n");
						_sb.Append("		\r\n");
						_sb.Append("\r\n");*/
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Creates a non-presistable, non-cached class;  Calling any\r\n");
			_sb.Append("		/// database related methods will now immediately return.\r\n");
			_sb.Append("		/// No datalayer, no connection, etc\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		protected void CreateNonPersistable(){\r\n");
			if(_primaryKey!=null) 
				_sb.Append("			_bIsPersistable = false;\r\n");
			_sb.Append("			if (this._data == null)\r\n");
			_sb.Append("				this._data = new " + _dataClassName + "();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			if(_primaryKey!=null){
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Empties the cache of all objects.  No counters are reset.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static void FlushCache(){\r\n");
				_sb.Append("			_cacheManager.FlushCache(_cacheType,false,false);\r\n");
				_sb.Append("		}\r\n");
			}



			if(_primaryKey!=null){
				IDictionaryEnumerator enumPKColumns = _primaryKey.Columns.GetEnumerator();

				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Determines whether or not an object is in the cache.  It does NOT populate\r\n");
				_sb.Append("		/// this objects data from the cache.\r\n");
				_sb.Append("		/// </summary>\r\n");
				//add a param for each column of this unique key
				enumPKColumns.Reset();
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					_sb.Append("		/// <param name=\"l" + StringUtils.DBTableNameToTitleCase(c.Name) + "\"></param>\r\n");
				}
				_sb.Append("		public static bool QueryCache(");
			
				enumPKColumns.Reset();
				int tmpCounter = 0;
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					if(tmpCounter > 0) _sb.Append(", ");
					_sb.Append(CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) +
						" l" + StringUtils.DBTableNameToTitleCase(c.Name) );
					tmpCounter++;
				}
				_sb.Append(") {\r\n");
				_sb.Append("			if(_cacheManager.GetEnabled(_cacheType)){\r\n");
				_sb.Append("				ICachedObject cached = _cacheManager.QueryCache(_cacheType,");
				enumPKColumns.Reset();
				tmpCounter = 0;
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					if(tmpCounter>0) _sb.Append("+ ");
					_sb.Append(" Convert.ToString(l" + StringUtils.DBTableNameToTitleCase(c.Name) + ")" );
					tmpCounter++;
				}
				_sb.Append(");\r\n");

				_sb.Append("				return cached != null;\r\n");
				_sb.Append("			}else{\r\n");
				_sb.Append("				return false;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Determines whether or not an object is in the cache.  If a cached value is\r\n");
				_sb.Append("		/// found, the data from this class is replaced with the cached data.  This can be used\r\n");
				_sb.Append("		/// to \"reset\" an object is if has been altered and not updated to the db or cache yet.\r\n");
				_sb.Append("		/// </summary>\r\n");
				//add a param for each column of this unique key
				enumPKColumns.Reset();
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					_sb.Append("		/// <param name=\"l" + StringUtils.DBTableNameToTitleCase(c.Name) + "\"></param>\r\n");
				}
				_sb.Append("		/// <returns>A bool indicating success</returns>\r\n");
				_sb.Append("		public bool PopulateFromCache(");
				enumPKColumns.Reset();
				tmpCounter = 0;
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					if(tmpCounter > 0) _sb.Append(", ");
					_sb.Append(CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) +
						" l" + StringUtils.DBTableNameToTitleCase(c.Name) );
					tmpCounter++;
				}
				_sb.Append(") {\r\n");
				_sb.Append("			if(_cacheManager.GetEnabled(_cacheType)){\r\n");
				_sb.Append("				ICachedObject cached = _cacheManager.QueryCache(_cacheType,");

				enumPKColumns.Reset();
				tmpCounter = 0;
				while(enumPKColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumPKColumns.Value;
					if(tmpCounter>0) _sb.Append("+ ");
					_sb.Append(" Convert.ToString(l" + StringUtils.DBTableNameToTitleCase(c.Name) + ")" );
					tmpCounter++;
				}
				_sb.Append(");\r\n");
				_sb.Append("				bool success = cached != null;\r\n");
				_sb.Append("				if(success) _data = ("+_dataClassName+") cached;\r\n");
				_sb.Append("				return success;\r\n");
				_sb.Append("			}else{\r\n");
				_sb.Append("				return false;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
			}

			_sb.Append("\r\n");
			_sb.Append("		#endregion Methods\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#region Properties\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Gets a bool indicating whether this class is populated with \r\n");
			_sb.Append("		/// data from the database;  Inserts also cause this to return\r\n");
			_sb.Append("		/// true;\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		public bool PopulatedFromDatabase{\r\n");
			_sb.Append("			get{\r\n");
			_sb.Append("				return _bPopulatedFromDB;\r\n");
			_sb.Append("			}\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			if(_primaryKey!=null){
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets or sets a value determining if caching is enabled for this class.  This can be overridden by the user\r\n");
				_sb.Append("		/// if CacheConfiguration.EnableUserConfiguration is true.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static bool CacheEnabled{\r\n");
				//maybe here i need to return false if there is no primary or unique keys
				_sb.Append("			get { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				return _cacheProps.Enabled;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("			set { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				_cacheProps.Enabled = value;\r\n");
				_sb.Append("				//make sure and reset the cache properties from the CacheConfiguration\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets or sets a value limiting the number of objects in the cache for this class.  \r\n");
				_sb.Append("		/// This can be overridden by the user if CacheConfiguration.EnableUserConfiguration is true.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static int MaxItemsCached{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				return _cacheProps.MaxItems;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("			set { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				_cacheProps.MaxItems = value;\r\n");
				_sb.Append("				//make sure and reset the cache properties from the CacheConfiguration\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets or sets a value limiting the number of minutes a instance of this class can\r\n");
				_sb.Append("		/// remain in the cache.  \r\n");
				_sb.Append("		/// This can be overridden by the user if CacheConfiguration.EnableUserConfiguration is true.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static int MaxLifeOfCachedObjects{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				return _cacheProps.MaxLife;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("			set { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				_cacheProps.MaxLife = value;\r\n");
				_sb.Append("				//make sure and reset the cache properties from the CacheConfiguration\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets or sets a value limiting the number of minutes a instance of this class can\r\n");
				_sb.Append("		/// remain in the cache WITHOUT any cache hits.  \r\n");
				_sb.Append("		/// This can be overridden by the user if CacheConfiguration.EnableUserConfiguration is true.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static int MaxLifeOfUnusedCachedObjects{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				return _cacheProps.UnusedThreshold;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("			set { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				_cacheProps.UnusedThreshold = value;\r\n");
				_sb.Append("				//make sure and reset the cache properties from the CacheConfiguration\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets or sets a value defining whether or not popularity (the number of queries on\r\n");
				_sb.Append("		/// an object) should be a factor in determing what is cached.\r\n");
				_sb.Append("		/// This can be overridden by the user if CacheConfiguration.EnableUserConfiguration is true.\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static bool UsePopularCaching{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				return _cacheProps.UsePopularCaching;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("			set { \r\n");
				_sb.Append("				InitCacheConfiguration();\r\n");
				_sb.Append("				_cacheProps.UsePopularCaching = value;\r\n");
				_sb.Append("				//make sure and reset the cache properties from the CacheConfiguration\r\n");
				_sb.Append("				SetCacheConfiguration();\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Gets the Cacheobject to view statistics\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		public static CacheStatistics CacheStatistics{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				return _cacheManager.GetStatistics(_cacheType);\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
				_sb.Append("		/// <summary>\r\n");
				_sb.Append("		/// Indicates if this is a database object or a stand alone object\r\n");
				_sb.Append("		/// </summary>\r\n");
				_sb.Append("		protected bool Persistable{\r\n");
				_sb.Append("			get { \r\n");
				_sb.Append("				return _bIsPersistable;\r\n");
				_sb.Append("			}\r\n");
				_sb.Append("		}\r\n");
				_sb.Append("\r\n");
			}
			_sb.Append("\r\n");


			BuildPropertyForEachColumn();

			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Returns the inner class that contains just the data\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		public " + _nameSpace + ".DBObjects.BaseClasses." + _baseClassName + "." + _dataClassName + " DBFields {\r\n");
			_sb.Append("			get {\r\n");
			_sb.Append("				return this._data;\r\n");
			_sb.Append("			}\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		#endregion Properties\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// This nested class just contains just the data.\r\n");
			_sb.Append("		/// This is what is actually cached id it is enabled.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		public sealed class " + _dataClassName);
			if(_primaryKey!=null) _sb.Append(" : ICachedObject");
			_sb.Append(" {\r\n");

			_sb.Append("\r\n");

			BuildInnerClassLocalMembers();

			_sb.Append("\r\n");
			_sb.Append("			#region Constructors\r\n");
			_sb.Append("			/// <summary>\r\n");
			_sb.Append("			/// Prevents instantiation of objects of this class except\r\n");
			_sb.Append("			/// within the datalayer.\r\n");
			_sb.Append("			/// </summary>\r\n");
			_sb.Append("			internal " + _dataClassName + "() {\r\n");
			_sb.Append("			}\r\n");
			_sb.Append("\r\n");
			_sb.Append("			#endregion Constructors\r\n");
			_sb.Append("\r\n");

			BuildInnerClassProperties();

			_sb.Append("			#region ICachedObject Impl\r\n");
			_sb.Append("			/// <summary>\r\n");
			_sb.Append("			/// Returns \"" + _nameSpace + ".BaseClasses." + _dataClassName + "\"\r\n");
			_sb.Append("			/// </summary>\r\n");
			_sb.Append("			/// <returns></returns>\r\n");
			_sb.Append("			public string GetCacheObjectType(){\r\n");
			_sb.Append("				return this.GetType().Name.Substring(0,this.GetType().Name.Length-4);\r\n");
			_sb.Append("			}\r\n");
			_sb.Append("\r\n");
			
			BuildGetCacheKeyMethod();

			_sb.Append("			#endregion ICachedObject Impl\r\n");
			_sb.Append("\r\n");
			_sb.Append("		}//end class \r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("	}//end class \r\n");
			_sb.Append("\r\n");
			_sb.Append("}//end namespace \r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");

		}

	}
}
