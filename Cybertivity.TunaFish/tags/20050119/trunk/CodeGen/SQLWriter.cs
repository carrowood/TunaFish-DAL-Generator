using System;
using System.Collections;
using System.Text;
using System.IO;

using Cybertivity.DAL.Generator.Common;
using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.DAL.Generator.CodeGen
{
	/// <summary>
	/// Summary description for SQLWriter.
	/// </summary>
	public class SQLWriter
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
		private static bool _readOnly = false;



		internal static void Generate(
			string outdir, 
			TableOptions to, 
			IDBTableInfo table, 
			string namespc, 
			string dbName, 
			bool useCaching,
			string fileName,
			string storedProcText) 
		{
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
			if(_table is Sql2kTableInfo){
				Sql2kTableInfo sqltable = (Sql2kTableInfo) _table;
				if(sqltable.Type==TableType.View){
					_readOnly = true;
				}
			}

			_sb = new StringBuilder();
			BuildContents();
			WriteContentsToFile(fileName);
		}

		private static void WriteContentsToFile(string fileName) {
			FileStream fs = new FileStream(fileName,
				FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);

			fs.Position = fs.Length;

			StreamWriter sw = new StreamWriter(fs);
			sw.Write(_sb.ToString());
			sw.Flush();
			sw.Close();
			fs.Close();
		}

		private static void BuildDropQueries(){

			if(_primaryKey != null){
				IDictionaryEnumerator enumUniqueKeys = _uniqueKeys.GetEnumerator();
				while(enumUniqueKeys.MoveNext()){
					IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;

					if(k!=null & !_readOnly){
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

							_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "   ******/\r\n");
							_sb.Append("if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[" + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)\r\n");
							_sb.Append("drop procedure [dbo].[" + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "]\r\n");
							_sb.Append("GO\r\n");
							_sb.Append("\r\n");
						}
					}
				}


				enumUniqueKeys.Reset();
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


							_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "   ******/\r\n");
							_sb.Append("if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[" + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)\r\n");
							_sb.Append("drop procedure [dbo].[" + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "]\r\n");
							_sb.Append("GO\r\n");
							_sb.Append("\r\n");

						}
					}
				}
			}

			if( !_readOnly){

				_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_insert   ******/\r\n");
				_sb.Append("if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[" + _storedProcText + _tableOptions.ClassName + "_insert]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)\r\n");
				_sb.Append("drop procedure [dbo].[" + _storedProcText + _tableOptions.ClassName + "_insert]\r\n");
				_sb.Append("GO\r\n");
				_sb.Append("\r\n");

				_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_update   ******/\r\n");
				_sb.Append("if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[" + _storedProcText + _tableOptions.ClassName + "_update]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)\r\n");
				_sb.Append("drop procedure [dbo].[" + _storedProcText + _tableOptions.ClassName + "_update]\r\n");
				_sb.Append("GO\r\n");
				_sb.Append("\r\n");
			}
		}

		private static void BuildDeleteByQueries(DateTime now){
			ArrayList completed = new ArrayList();

			if(_primaryKey != null  & !_readOnly){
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
							if(!completed.Contains(keyNameFromColumns)){
								_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("SET ANSI_NULLS OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("\r\n");

								_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "  ******/\r\n");
								_sb.Append("/*----------------------------------------------------------------------------------------------\r\n");
								_sb.Append("Description:\r\n");
								_sb.Append("	Deletes a row from the " + _table.TableName + " table with the \r\n");
								_sb.Append("	matching parameter(s)\r\n");
								_sb.Append("	Used by the "+_nameSpace+"\r\n");
								_sb.Append("	.NET class library.\r\n");
								_sb.Append("Created:\r\n");
								_sb.Append("	" + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
								_sb.Append("\r\n");
								_sb.Append("DO NOT EDIT.  THIS PROCEDURE WAS CREATED BY A \r\n");
								_sb.Append("TOOL.  YOUR EDITS MAY BE LOST!\r\n");
								_sb.Append("(Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
								_sb.Append("----------------------------------------------------------------------------------------------*/\r\n");
								_sb.Append("\r\n");
								_sb.Append("CREATE PROCEDURE [DBO].[" + _storedProcText + _tableOptions.ClassName + "_delete_by_" + keyNameFromColumns + "] \r\n");
								_sb.Append("\r\n");

								int counter = 0;
								enumKeyColumns.Reset();
								while(enumKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
									if(counter>0) _sb.Append(",\r\n	");
									_sb.Append("	@"+StringUtils.DBTableNameToTitleCase(c.Name)+" " + c.SqlDataType.ToString().ToUpper());
									if(c.SqlDataType.ToString().ToUpper() == "CHAR"  || c.SqlDataType.ToString().ToUpper() == "VARCHAR" ) {
										_sb.Append("("+ c.MaxLength +")" + "\r\n");
									}else{
										_sb.Append("\r\n");
									}
									counter++;
								}
								_sb.Append("\r\n");

								_sb.Append("\r\n");
								_sb.Append("AS\r\n");
								_sb.Append("\r\n");
								_sb.Append("DELETE FROM [DBO].[" + _table.TableName + "] "+AddLockingHintForDelete()+"\r\n");

								//_sb.Append("WHERE [rowguid] = @RowGUID\r\n");
								enumKeyColumns.Reset();
								counter = 0;
								while(enumKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
									if(counter==0){
										_sb.Append("WHERE [" + c.Name + "] = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");
									}else{
										_sb.Append("	AND [" + c.Name + "] = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");
									}
									counter++;
								}

								_sb.Append("GO\r\n");
								_sb.Append("\r\n");
								_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("SET ANSI_NULLS ON \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("\r\n");

								completed.Add(keyNameFromColumns);
							}
						}
					}
				}
			}
		}

		private static void BuildGetByQueries(DateTime now){
			ArrayList completed = new ArrayList();
			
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
							if(!completed.Contains(keyNameFromColumns)){
								_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("SET ANSI_NULLS OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("\r\n");

								_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "   ******/\r\n");
								_sb.Append("/*----------------------------------------------------------------------------------------------\r\n");
								_sb.Append("Description:\r\n");
								_sb.Append("	Returns a row from the " + _table.TableName + " table with the \r\n");
								_sb.Append("	matching parameter(s)\r\n");
								_sb.Append("	Used by the "+_nameSpace+"\r\n");
								_sb.Append("	.NET class library.\r\n");
								_sb.Append("Created:\r\n");
								_sb.Append("	" + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
								_sb.Append("\r\n");
								_sb.Append("DO NOT EDIT.  THIS PROCEDURE WAS CREATED BY A \r\n");
								_sb.Append("TOOL.  YOUR EDITS MAY BE LOST!\r\n");
								_sb.Append("(Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
								_sb.Append("----------------------------------------------------------------------------------------------*/\r\n");
								_sb.Append("\r\n");
								_sb.Append("CREATE PROCEDURE [DBO].[" + _storedProcText + _tableOptions.ClassName + "_get_by_" + keyNameFromColumns + "] \r\n");
								_sb.Append("\r\n");

								int counter = 0;
								enumKeyColumns.Reset();
								while(enumKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
									if(counter>0) _sb.Append(",\r\n	");
									_sb.Append("	@"+StringUtils.DBTableNameToTitleCase(c.Name)+" " + c.SqlDataType.ToString().ToUpper());
									if(c.SqlDataType.ToString().ToUpper() == "CHAR"  || c.SqlDataType.ToString().ToUpper() == "VARCHAR" ) {
										_sb.Append("("+ c.MaxLength +")" + "\r\n");
									}else{
										_sb.Append("\r\n");
									}
									counter++;
								}
								_sb.Append("\r\n");

								_sb.Append("\r\n");
								_sb.Append("AS\r\n");
								_sb.Append("\r\n");
								_sb.Append("SELECT * \r\n");
								_sb.Append("FROM [DBO].[" + _table.TableName + "] "+AddLockingHintForSelect()+"\r\n");

								//_sb.Append("WHERE [rowguid] = @RowGUID\r\n");
								enumKeyColumns.Reset();
								counter = 0;
								while(enumKeyColumns.MoveNext()){
									IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
									if(counter==0){
										_sb.Append("WHERE [" + c.Name + "] = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");
									}else{
										_sb.Append("	AND [" + c.Name + "] = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");
									}
									counter++;
								}

								_sb.Append("GO\r\n");
								_sb.Append("\r\n");
								_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("SET ANSI_NULLS ON \r\n");
								_sb.Append("GO\r\n");
								_sb.Append("\r\n");

								completed.Add(keyNameFromColumns);
							}
						}
					}
				}
			}
		}

		private static bool TableHasIdentity(){
			bool rtnVal = false;
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext() & !rtnVal){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if(c.IsIdentity) rtnVal = true;
			}
			return rtnVal;
		}

		private static bool TableHasUniqueIdentifier(){
			bool rtnVal = false;
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext() & !rtnVal){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if(c.DataType.Name.ToLower()=="sqlguid") rtnVal = true;
			}
			return rtnVal;
		}

		private static bool TableHasUniqueIdentifierNotNullable(){
			bool rtnVal = false;
			if(TableHasUniqueIdentifier()){
				IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
				while(enumColumns.MoveNext() & !rtnVal){
					IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
					if(c.DataType.Name.ToLower()=="sqlguid"  && !c.IsNullable) rtnVal = true;
				}
			}
			return rtnVal;
		}

		private static bool PkIsIdentity(){
			bool rtnVal = false;
			if(_primaryKey!=null){
				if(_primaryKey.Columns.Count==1){
					DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
					pkEnum.MoveNext();
					IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
					rtnVal = pkCol.IsIdentity;
				}
			}
			return rtnVal;
		}

		private static string GetPkColumnNames(){
			DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
			string pkColumnName = string.Empty;
			while(pkEnum.MoveNext()){
				IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
				pkColumnName += pkCol.Name;
			}
			return pkColumnName;
		}

		private static bool ColumnIsPartOfPK(IDBColumnInfo colToCheck){
			bool rtnVal = false;
			DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
			while(pkEnum.MoveNext() & !rtnVal){
				IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
				if(colToCheck.Name == pkCol.Name) rtnVal = true;
			}
			return rtnVal;
		}

		private static void BuildInsertQueries(DateTime now){

			if(_readOnly) return;

			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();

			_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
			_sb.Append("GO\r\n");
			_sb.Append("SET ANSI_NULLS OFF \r\n");
			_sb.Append("GO\r\n");
			_sb.Append("\r\n");

			_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_insert   ******/\r\n");
			_sb.Append("/*----------------------------------------------------------------------------------------------\r\n");
			_sb.Append("Description:\r\n");
			_sb.Append("	Inserts a row into the " + _table.TableName + " table with the \r\n");
			_sb.Append("	supplied data\r\n");
			_sb.Append("	Used by the "+_nameSpace+"\r\n");
			_sb.Append("	.NET class library.\r\n");
			_sb.Append("Created:\r\n");
			_sb.Append("	" + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
			_sb.Append("\r\n");
			_sb.Append("DO NOT EDIT.  THIS PROCEDURE WAS CREATED BY A \r\n");
			_sb.Append("TOOL.  YOUR EDITS MAY BE LOST!\r\n");
			_sb.Append("(Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
			_sb.Append("----------------------------------------------------------------------------------------------*/\r\n");
			_sb.Append("\r\n");
			_sb.Append("CREATE PROCEDURE [DBO].[" + _storedProcText + _tableOptions.ClassName + "_insert] \r\n");
			_sb.Append("	\r\n");

			//_sb.Append("	@AddressId INT,\r\n");
			//_sb.Append("	@SocialNum CHAR(9),\r\n");
			enumColumns.Reset();
			int counter = 0;
			while(enumColumns.MoveNext()){
				if (counter>0) _sb.Append(",\r\n");
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				_sb.Append("	@"+StringUtils.DBTableNameToTitleCase(c.Name)+" " + c.SqlDataType.ToString().ToUpper());
				if(c.MaxLength>0 
					& c.SqlDataType.ToString().ToLower() != "text" 
					& c.SqlDataType.ToString().ToLower() != "ntext"
					& c.SqlDataType.ToString().ToLower() != "image")
					_sb.Append("(" + c.MaxLength + ")");

				counter++;
			}
			_sb.Append("\r\n");

			_sb.Append("\r\n");
			_sb.Append("AS\r\n");
			_sb.Append("\r\n");

			if(TableHasIdentity()){
				_sb.Append("DECLARE @ident AS INT\r\n");
				_sb.Append("\r\n");
			}

			bool hasGuid = false;
			string firstGuidColName = string.Empty;
	
			//deal with uids
			//find the column; if null, create newid;  set @uid
			enumColumns.Reset();
			counter = 0;
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if(c.DataType.Name.ToLower()=="sqlguid"){
					//_sb.Append("DECLARE @uid AS uniqueidentifier\r\n");
					_sb.Append("IF @"+StringUtils.DBTableNameToTitleCase(c.Name)+" IS NULL\r\n");
					_sb.Append("BEGIN\r\n");
					_sb.Append("	SET @"+StringUtils.DBTableNameToTitleCase(c.Name)+ " = newId()\r\n");
					_sb.Append("END\r\n");
					_sb.Append("\r\n");
					counter++;
					hasGuid = true;
					if (firstGuidColName ==string.Empty) firstGuidColName = c.Name;
				}
			}
			

			_sb.Append("INSERT INTO [dbo].[" + _table.TableName  + "] "+AddLockingHintForInsert()+" \r\n");
			_sb.Append("(\r\n");

			//if not identity, or if not nullable with def value
			enumColumns.Reset();
			counter = 0;
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				bool bHasDefaultValue = c.DefaultValue!=DBNull.Value;
				if(( !c.IsIdentity & (!bHasDefaultValue || c.IsNullable)) || (c.DataType.Name.ToLower()=="sqlguid")){
					if(c is Sql2kColumnInfo){
						Sql2kColumnInfo c2k = (Sql2kColumnInfo) c;
						if(c2k.IsComputed) continue;
					}
					if (counter>0) _sb.Append(",\r\n");
					//_sb.Append("	[social_num], \r\n");
					_sb.Append("	[" + c.Name + "]");
					counter++;
				}
			}
			_sb.Append("\r\n");
			
			_sb.Append(")\r\n");
			_sb.Append("VALUES\r\n");
			_sb.Append("(\r\n");

			//if not identity, or if not nullable with def value
			counter = 0;
			enumColumns.Reset();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				bool bHasDefaultValue = c.DefaultValue!=DBNull.Value;
				if( !c.IsIdentity & (!bHasDefaultValue || c.IsNullable) || (c.DataType.Name.ToLower()=="sqlguid")){
					if(c is Sql2kColumnInfo){
						Sql2kColumnInfo c2k = (Sql2kColumnInfo) c;
						if(c2k.IsComputed) continue;
					}
					if (counter>0) _sb.Append(",\r\n");
					//_sb.Append("	@SocialNum,\r\n");;
					_sb.Append("	@"+StringUtils.DBTableNameToTitleCase(c.Name));
					counter++;
				}
			}
			_sb.Append("\r\n");
						
			_sb.Append(")\r\n");
			_sb.Append("\r\n");
			if(TableHasIdentity()){
				_sb.Append("SET @ident = SCOPE_IDENTITY()\r\n");
				_sb.Append("\r\n");
			}


			//	Update all columns that were not updated above; that is those with a default value
			//and are not nullable.  Do not update it if it has the SQL2k isRowGuid property set
			if( !( _primaryKey==null)){
				
				//if not identity, or if not nullable with def value
				enumColumns.Reset();
				while(enumColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
					bool bHasDefaultValue = (c.DefaultValue!=DBNull.Value);
					StringBuilder localSb = new StringBuilder();
					if(! c.IsIdentity & ( bHasDefaultValue & !c.IsNullable) & (GetPkColumnNames() != c.Name) ){		
						if(c is Sql2kColumnInfo){
							Sql2kColumnInfo c2k = (Sql2kColumnInfo) c;
							if(c2k.IsRowGuidCol) continue;
						}
						localSb.Append("IF @"+StringUtils.DBTableNameToTitleCase(c.Name)+" IS NOT NULL\r\n");
						localSb.Append("	BEGIN\r\n");
						localSb.Append("		UPDATE [" + _table.TableName + "] "+AddLockingHintForUpdate()+"\r\n");
						localSb.Append("		SET [" + c.Name + "] = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");

						//If the pk is an identity then use the @ident param. If the pk is a single column pk, 
						//and NOT an identity, then use that to update them.  Make sure the column we are updating is not the pk in this case.
						//	If the PK is a multi-column, non identity, then use it, including a parameter for each column
						bool bSuppressEnd = false;
						if(PkIsIdentity()){
							localSb.Append("		WHERE ["+ GetPkColumnNames() +"] = @ident\r\n");  //pk - ident
							_sb.Append(localSb.ToString());
						}else if( _primaryKey.Columns.Count==1 & !PkIsIdentity() & GetPkColumnNames() != c.Name){
							DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
							pkEnum.MoveNext();	
							IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;

							localSb.Append("		WHERE ["+ pkCol.Name +"] = @"
								+StringUtils.DBTableNameToTitleCase(pkCol.Name)+"\r\n");  //pk - not ident
							_sb.Append(localSb.ToString());
						}else if( _primaryKey.Columns.Count>1 & !ColumnIsPartOfPK(c) ){
							DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
							string pkColumnName = string.Empty;
							int pkColCounter = 0;							
							while(pkEnum.MoveNext()){
								IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
								//localSb.Append("		WHERE ["+ pkCol.Name +"] = "+ 
								//	"@"+StringUtils.DBTableNameToTitleCase(pkCol.Name)+"\r\n");
								if(pkColCounter>0) {
									localSb.Append("			AND  ["+ pkCol.Name +"] = ");
								}else{
									localSb.Append("		WHERE ["+ pkCol.Name +"] = ");
								}
								localSb.Append("@"+StringUtils.DBTableNameToTitleCase(pkCol.Name)+"\r\n");
								pkColCounter++;
							}
							localSb.Append("\r\n"); 
							_sb.Append(localSb.ToString());
						}else if( _primaryKey.Columns.Count==1 & !PkIsIdentity() & GetPkColumnNames() == c.Name){ 
							//like rowguid columns as pks
							DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
							pkEnum.MoveNext();	
							IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
							localSb.Append("		WHERE ["+ pkCol.Name +"] = @"+StringUtils.DBTableNameToTitleCase(pkCol.Name)+"\r\n");
							_sb.Append(localSb.ToString());
						}else if(  hasGuid ){
							//for a p key that is multicolumn and we are trying to update one of these columns, we can use a guid if it exists
							localSb.Append("		WHERE ["+ firstGuidColName +"] = @"+StringUtils.DBTableNameToTitleCase(firstGuidColName)+"\r\n"); 
							_sb.Append(localSb.ToString());
						}else if( ColumnIsPartOfPK(c) ){
							//for a p key that is multicolumn with no rowguid; oh well? what now
							_sb.Append("--hmmm, I do not know how to update this column: "+c.Name+"\r\n"); 
							bSuppressEnd = true;
						}else{
							_sb.Append("--hmmm, I was unable to create an update section for this column: "+c.Name+"\r\n"); 
							
						}


						if( TableHasIdentity() & GetPkColumnNames() == c.Name){
							_sb.Append("\r\n");
							_sb.Append("		SET @ident = @"+StringUtils.DBTableNameToTitleCase(c.Name)+"\r\n");
						}
						if( !bSuppressEnd) _sb.Append("	END\r\n");
						_sb.Append("\r\n");

					}
				}
				_sb.Append("\r\n");
				_sb.Append("\r\n");
				//_sb.Append("EXEC " + _storedProcText + _tableOptions.ClassName 
				//	+ "_get_by_"+StringUtils.DBTableNameToTitleCase(_primaryKey.Columns..Name)+" @ident\r\n");
				if(PkIsIdentity()){
					_sb.Append("EXEC " + _storedProcText + _tableOptions.ClassName 
					+ "_get_by_"+StringUtils.DBTableNameToTitleCase(GetPkColumnNames())+" @ident\r\n");
				}else if( (_primaryKey.Columns.Count==1) & !PkIsIdentity()){
					_sb.Append("EXEC " + _storedProcText + _tableOptions.ClassName 
						+ "_get_by_"+StringUtils.DBTableNameToTitleCase(GetPkColumnNames())+" @"
						+ StringUtils.DBTableNameToTitleCase(GetPkColumnNames())+"\r\n");
				}else if( _primaryKey.Columns.Count>1 ){
					_sb.Append("EXEC " + _storedProcText + _tableOptions.ClassName 
						+ "_get_by_"+StringUtils.DBTableNameToTitleCase(GetPkColumnNames()));
					DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
					string pkColumnName = string.Empty;
					int pkColCounter = 0;
					while(pkEnum.MoveNext()){
						IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
						if(pkColCounter>0) _sb.Append(", ");
						_sb.Append(" @" + StringUtils.DBTableNameToTitleCase(pkCol.Name));
						pkColCounter ++;
					}
					_sb.Append("\r\n");
				}else{
					_sb.Append("		ERROR --hmmm, should there be something here?\r\n"); 
				}
				_sb.Append("GO\r\n");
			}

			_sb.Append("\r\n");
			_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
			_sb.Append("GO\r\n");
			_sb.Append("SET ANSI_NULLS ON \r\n");
			_sb.Append("GO\r\n");
			_sb.Append("\r\n");
		}

		private static void BuildUpdateQueries(DateTime now){
			//if there is no primary, we can not do an update automatically
			if( _primaryKey!=null & !_readOnly){
				IDictionaryEnumerator enumColumns = _columns.GetEnumerator();

				_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
				_sb.Append("GO\r\n");
				_sb.Append("SET ANSI_NULLS OFF \r\n");
				_sb.Append("GO\r\n");
				_sb.Append("\r\n");

				_sb.Append("/****** Object:  Stored Procedure dbo." + _storedProcText + _tableOptions.ClassName + "_update   ******/\r\n");
				_sb.Append("/*----------------------------------------------------------------------------------------------\r\n");
				_sb.Append("Description:\r\n");
				_sb.Append("	Updates a row in the " + _table.TableName + " table with the \r\n");
				_sb.Append("	supplied data\r\n");
				_sb.Append("	Used by the "+_nameSpace+"\r\n");
				_sb.Append("	.NET class library.\r\n");
				_sb.Append("Created:\r\n");
				_sb.Append("	" + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
				_sb.Append("\r\n");
				_sb.Append("DO NOT EDIT.  THIS PROCEDURE WAS CREATED BY A \r\n");
				_sb.Append("TOOL.  YOUR EDITS MAY BE LOST!\r\n");
				_sb.Append("(Generated by assembly version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
				_sb.Append("----------------------------------------------------------------------------------------------*/\r\n");
				_sb.Append("\r\n");
				_sb.Append("CREATE PROCEDURE [DBO].[" + _storedProcText + _tableOptions.ClassName + "_update] \r\n");
				_sb.Append("	\r\n");


				//_sb.Append("	@AddressId INT,\r\n");
				//_sb.Append("	@SocialNum CHAR(9),\r\n");
				enumColumns.Reset();
				int counter = 0;
				while(enumColumns.MoveNext()){
					if (counter>0) _sb.Append(",\r\n");
					IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
					_sb.Append("	@"+StringUtils.DBTableNameToTitleCase(c.Name)+" " + c.SqlDataType.ToString().ToUpper());
					if(c.MaxLength>0 
						& c.SqlDataType.ToString().ToLower() != "text" 
						& c.SqlDataType.ToString().ToLower() != "ntext"
						& c.SqlDataType.ToString().ToLower() != "image")
						_sb.Append("(" + c.MaxLength + ")");
					counter++;
				}
				_sb.Append("\r\n");

				_sb.Append("\r\n");
				_sb.Append("AS\r\n");
				_sb.Append("\r\n");
				_sb.Append("UPDATE [dbo].[" + _table.TableName + "] "+AddLockingHintForUpdate()+"\r\n");
				_sb.Append("\r\n");
				_sb.Append("	SET \r\n");

				//_sb.Append("	[social_num] = @SocialNum,\r\n");
				//_sb.Append("	[datetime]  = @Datetime,\r\n");
				counter = 0;
				enumColumns.Reset();
				while(enumColumns.MoveNext()){
					IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
					if(! c.IsIdentity){
						if(c is Sql2kColumnInfo){
							Sql2kColumnInfo c2k = (Sql2kColumnInfo) c;
							if(c2k.IsComputed) continue;
							if(c2k.IsRowGuidCol) continue;
						}
						if (counter>0) _sb.Append(",\r\n");
						_sb.Append("	["+c.Name+"]  = @"+StringUtils.DBTableNameToTitleCase(c.Name));
						counter++;
					}
				}
				_sb.Append("\r\n");

				_sb.Append("\r\n");

				DBColumnInfoCollectionEnumerator pkEnum = _primaryKey.Columns.GetEnumerator();
				string pkColumnName = string.Empty;
				int pkColCounter = 0;
				while(pkEnum.MoveNext()){
					IDBColumnInfo pkCol = (IDBColumnInfo) pkEnum.Value;
					if(pkColCounter>0) {
						_sb.Append("\r\n	");
						_sb.Append("AND [" + pkCol.Name + "] = @" + StringUtils.DBTableNameToTitleCase(pkCol.Name));
					}else{
						_sb.Append("WHERE [" + pkCol.Name + "] = @" + StringUtils.DBTableNameToTitleCase(pkCol.Name));
					}
					pkColCounter ++;
				}
				_sb.Append("\r\n");

				_sb.Append("GO\r\n");
				_sb.Append("\r\n");
				_sb.Append("SET QUOTED_IDENTIFIER OFF \r\n");
				_sb.Append("GO\r\n");
				_sb.Append("SET ANSI_NULLS ON \r\n");
				_sb.Append("GO\r\n");
			}

		}

															
		private static void BuildContents(){
			DateTime now = DateTime.Now;
			_sb.Append("/******  Script Date: " + now.ToShortDateString() + " " + now.ToShortTimeString() + "  ******/\r\n");
			_sb.Append("/******                                     ******/\r\n");
			_sb.Append("/******             DO NOT EDIT             ******/\r\n");
			_sb.Append("/****** THIS SCRIPT WAS GENERATED BY A TOOL ******/\r\n");
			_sb.Append("/****** (Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")  ******/\r\n");
			_sb.Append("/******                                     ******/\r\n");
			_sb.Append("\r\n");

			int headerSize = _sb.Length;

			BuildDropQueries();

			BuildDeleteByQueries(now);

			BuildGetByQueries(now);

			BuildInsertQueries(now);

			BuildUpdateQueries(now);
			
			if(_sb.Length == headerSize){
				//nothing was done; don't write empty header
				_sb.Remove(0,headerSize);
				_sb.Append("-- Nothing to do for table: "  + _tableName +"\r\n\r\n");
			}else{
				_sb.Append("\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n");
			}

		}

		private static string AddLockingHintForSelect(){
			string rtn = string.Empty;
			if(_tableOptions is SQL2kTableOptions){
				SQL2kTableOptions sto = (SQL2kTableOptions) _tableOptions;
				if(sto.LockingHintsForSelect != Sql2kLockingHintsForSelect.Unspecified){
					string hint = Enum.GetName(typeof(Sql2kLockingHintsForSelect),sto.LockingHintsForSelect);				
					rtn = " WITH(" + hint.ToUpper() + ") ";
				}
			}
			return rtn;
		}

		private static string AddLockingHintForInsert(){
			string rtn = string.Empty;
			if(_tableOptions is SQL2kTableOptions){
				SQL2kTableOptions sto = (SQL2kTableOptions) _tableOptions;
				if(sto.LockingHintsForInsert != Sql2kLockingHintsForNonSelect.Unspecified){
					string hint = Enum.GetName(typeof(Sql2kLockingHintsForNonSelect),sto.LockingHintsForInsert);				
					rtn = " WITH(" + hint.ToUpper() + ") ";
				}
			}
			return rtn;
		}

		private static string AddLockingHintForUpdate(){
			string rtn = string.Empty;
			if(_tableOptions is SQL2kTableOptions){
				SQL2kTableOptions sto = (SQL2kTableOptions) _tableOptions;
				if(sto.LockingHintsForUpdate != Sql2kLockingHintsForNonSelect.Unspecified){
					string hint = Enum.GetName(typeof(Sql2kLockingHintsForNonSelect),sto.LockingHintsForUpdate);				
					rtn = " WITH(" + hint.ToUpper() + ") ";
				}
			}
			return rtn;
		}

		private static string AddLockingHintForDelete(){
			string rtn = string.Empty;
			if(_tableOptions is SQL2kTableOptions){
				SQL2kTableOptions sto = (SQL2kTableOptions) _tableOptions;
				if(sto.LockingHintsForDelete != Sql2kLockingHintsForNonSelect.Unspecified){
					string hint = Enum.GetName(typeof(Sql2kLockingHintsForNonSelect),sto.LockingHintsForDelete);				
					rtn = " WITH(" + hint.ToUpper() + ") ";
				}
			}
			return rtn;
		}
	}
}
