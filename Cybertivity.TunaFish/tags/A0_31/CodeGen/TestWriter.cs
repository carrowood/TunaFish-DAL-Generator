using System;
using System.Collections;
using System.Text;
using System.IO;

using Cybertivity.TunaFish.Common;
using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.TunaFish.CodeGen {
	/// <summary>
	/// Summary description for TestWriter.
	/// </summary>
	public class TestWriter {
		private static StringBuilder _sb;
		private static TableOptions _tableOptions = null;
		private static IDBTableInfo _table = null;
		private static string _nameSpace = null;
		private static string _outdir = null;
		private static string _dbName = null;
		private static string _tableName = null;
		private static string _baseClassName = null;
		private static string _testClassName = null;
		private static string _dataClassName = null;
		private static DBColumnInfoCollection _columns =  null;
		private static bool _useCaching = true;
		private static DBUniqueKeyCollection _uniqueKeys = null;
		private static IDBUniqueKey _primaryKey = null;  //assuming theres not more than one



		internal static void Generate(
			ref string outdir, 
			ref TableOptions to, 
			ref IDBTableInfo table, 
			ref string namespc, 
			ref string dbName, 
			ref bool useCaching) {
			_tableOptions = to;
			_table = table;
			_nameSpace = namespc;
			_outdir = outdir;
			_dbName = dbName;
			_baseClassName = _tableOptions.ClassName + "Base";
			_dataClassName = _tableOptions.ClassName + "Data";
			_testClassName = _tableOptions.ClassName + "Test";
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
			FileStream fs = new FileStream(_outdir + "//" + _testClassName + ".cs",
				FileMode.Create, FileAccess.Write, FileShare.None);

			StreamWriter sw = new StreamWriter(fs);
			sw.Write(_sb.ToString());
			sw.Close();
			fs.Close();
		}

		private static void BuildDBLessTest(){
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// The main thing we are looking for here is that the class knows not to make\r\n");
			_sb.Append("		/// any db calls for these objects.  If it does, you will get an object is null\r\n");
			_sb.Append("		/// error\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void CreateDBLess() {\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = new  " + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c2 = new  " + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			Assertion.Assert(\"Nonpersistable object did not return false on Commit\", c2.Commit()==false);\r\n");
							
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

							_sb.Append("			Assertion.Assert(\"Nonpersistable object did not return false on DeleteBy"+keyNameFromColumns+"\", c2.DeleteBy"+keyNameFromColumns+"()==false);\r\n");
						}
					}
				}
			}
			_sb.Append("			Assertion.Assert(\"The populated flag returns true for a nonpersistable object\", c1.PopulatedFromDatabase==false);\r\n");
			_sb.Append("			Assertion.Assert(\"The populated flag returns true for a nonpersistable object\", c2.PopulatedFromDatabase==false);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("	\r\n");
		}

		private static void BuildInsertNewTest(){ 
			_sb.Append("		\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Inserts a new " + _tableName + "\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void InsertNew() {\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,1);\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			//_sb.Append("			key2 = c1." + _tableOptions.ClassName + "Id;\r\n");
			//_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Insert failed\", \r\n");
			_sb.Append("				success\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			if(success){\r\n");

			//for each rowguid or pk that is not nullable w default
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if( (c.SqlDataType.ToString().ToLower()=="guid") ||
					(c.IsIdentity)){
					_sb.Append("				Assertion.Assert(\r\n");
					_sb.Append("					\"Commit reported a successful insert but the " + StringUtils.DBTableNameToTitleCase(c.Name) + " was not updated\", \r\n");
					_sb.Append("					c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " != -1\r\n");
					_sb.Append("					);\r\n");
				}
			}
		
			_sb.Append("			}\r\n");
			_sb.Append("			Assertion.Assert(\"Commit reported a successful insert but the populated flag returns false\", c1.PopulatedFromDatabase==true);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
		}

		private static void BuildGetByDeleteByTests(){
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
							_sb.Append("		[Test]\r\n");
							_sb.Append("		public void GetByAndDeleteBy"+keyNameFromColumns+"() {\r\n");
							_sb.Append("\r\n");
							_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
							_sb.Append("			PopulateMembers(c1,1);\r\n");
							_sb.Append("			\r\n");
							_sb.Append("			bool success = c1.Commit();\r\n");
							_sb.Append("\r\n");

							//_sb.Append("			Guid g = c1.Rowguid;\r\n");
							int i = 0;
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								_sb.Append("			" + CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name) 
									+ " x"+i+" = c1." + StringUtils.DBTableNameToTitleCase(c.Name) + ";\r\n");
								i++;
							}

							_sb.Append("\r\n");
							_sb.Append("			Assertion.Assert(\"Insert failed\", success);\r\n");
							_sb.Append("\r\n");

							//_sb.Append("			 " + _tableOptions.ClassName + "  c2 =  " + _tableOptions.ClassName + " .GetBy"+keyNameFromColumns+"(_dl,g);			\r\n");
							_sb.Append("			 " + _tableOptions.ClassName + "  c2 =  " + _tableOptions.ClassName + " .GetBy"+keyNameFromColumns+"(_dl");
							i = 0;
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								_sb.Append(",x"+i);
								i++;
							}
							_sb.Append(");\r\n");
							_sb.Append("\r\n");
							_sb.Append("			Assertion.Assert(\"Failed to return a known " + _tableName + " by "+keyNameFromColumns+"\", c2!=null);\r\n");
							_sb.Append("			if(c2!=null){\r\n");
							_sb.Append("				Assertion.Assert(\"The populated flag returned false\", c2.PopulatedFromDatabase==true);\r\n");
							_sb.Append("			}\r\n");
							_sb.Append("\r\n");
							_sb.Append("			c1.DeleteBy"+keyNameFromColumns+"();\r\n");
							_sb.Append("\r\n");
							_sb.Append("			c1 = null;\r\n");
							_sb.Append("			c2 = null;\r\n");
							//_sb.Append("			 " + _tableOptions.ClassName + "  c2 =  " + _tableOptions.ClassName + " .GetBy"+keyNameFromColumns+"(_dl,g);			\r\n");
							_sb.Append("			c2 =  " + _tableOptions.ClassName + " .GetBy"+keyNameFromColumns+"(_dl");
							i = 0;
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								_sb.Append(",x"+i);
								i++;
							}
							_sb.Append(");\r\n");
							_sb.Append("\r\n");;
							_sb.Append("\r\n");
							_sb.Append("			Assertion.Assert(\"The deleted row was populated from the database;\", c2.PopulatedFromDatabase==false);\r\n");
			

							_sb.Append("		}\r\n");
							_sb.Append("\r\n");
							_sb.Append("\r\n");
						}
					}
				}
			}
		}

		private static void BuildCheckPopulatedValues(){
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Inserts a new " + _tableName + ", pulls it back from the db, and checks each value.\r\n");
			_sb.Append("		/// If you run this test by itself instead of inthe suite, be sure and delete the\r\n");
			_sb.Append("		/// row or this test will blow up next time due to a dup rowguid.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void CheckPopulatedValues() {\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,2);\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Insert failed\", \r\n");
			_sb.Append("				success\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			if(success){\r\n");
			//_sb.Append("				key1 = c1." + _tableOptions.ClassName + " Id;\r\n");

			//for each rowguid or pk that is not nullable w default
			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if( (c.SqlDataType.ToString().ToLower()=="guid") ||
					(c.IsIdentity)){
					_sb.Append("				Assertion.Assert(\r\n");
					_sb.Append("					\"Commit reported a successful insert but the " + StringUtils.DBTableNameToTitleCase(c.Name) + " was not updated\", \r\n");
					_sb.Append("					c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " != -1\r\n");
					_sb.Append("					);\r\n");
				}
			}
			_sb.Append("\r\n");
			_sb.Append("				Assertion.Assert(\"Commit reported a successful insert but the populated flag returns false\", c1.PopulatedFromDatabase==true);\r\n");
			_sb.Append("\r\n");
			_sb.Append("				" + _tableOptions.ClassName + "  c2;\r\n"); 
		

			GetPopulateByDatalayerHelper("c1","c2");

			_sb.Append("				c1 = null;\r\n"); 

/*
			//_sb.Append("				c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("				c2 = _dl." + _tableOptions.ClassName + " (");
			i = 0;
			enumKeyColumns.Reset();
			while(enumKeyColumns.MoveNext()){
				_sb.Append(",x"+i);
				i++;
			}
			_sb.Append(");\r\n");*/
			_sb.Append("\r\n");

			enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				if(!c.IsIdentity){
					string sColtype = CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name).ToLower();
					if(sColtype=="string"){
						_sb.Append("				Assertion.Assert(\r\n");
						_sb.Append("					\"Populate failed to set the correct value for " 
							+ StringUtils.DBTableNameToTitleCase(c.Name) + "\", \r\n");
						_sb.Append("					c2." + StringUtils.DBTableNameToTitleCase(c.Name) + ".Trim() == \"2\"\r\n");
						_sb.Append("					);\r\n");
					}else if( (sColtype=="int16") ||
						(sColtype=="int32") ||
						(sColtype=="int64") ||
						(sColtype=="byte") ){
						_sb.Append("				Assertion.Assert(\r\n");
						_sb.Append("					\"Populate failed to set the correct value for " 
							+ StringUtils.DBTableNameToTitleCase(c.Name) + "\", \r\n");
						_sb.Append("					c2." + StringUtils.DBTableNameToTitleCase(c.Name) + " == 2 \r\n");
						_sb.Append("					);\r\n");
					} else if( (sColtype=="decimal") ||
						(sColtype=="single") ||
						(sColtype=="double") ){
						_sb.Append("				Assertion.Assert(\r\n");
						_sb.Append("					\"Populate failed to set the correct value for " 
							+ StringUtils.DBTableNameToTitleCase(c.Name) + "\", \r\n");
						_sb.Append("					c2." + StringUtils.DBTableNameToTitleCase(c.Name) + " == 2 \r\n");
						_sb.Append("					);\r\n");
					} else if(sColtype=="boolean"){
						_sb.Append("				Assertion.Assert(\r\n");
						_sb.Append("					\"Populate failed to set the correct value for " 
							+ StringUtils.DBTableNameToTitleCase(c.Name) + "\", \r\n");
						_sb.Append("					c2." + StringUtils.DBTableNameToTitleCase(c.Name) + " == true \r\n");
						_sb.Append("					);\r\n");
					} else if(sColtype=="datetime"){
						_sb.Append("				Assertion.Assert(\r\n");
						_sb.Append("					\"Populate failed to set the correct value for " 
							+ StringUtils.DBTableNameToTitleCase(c.Name) + "\", \r\n");
						_sb.Append("					c2." + StringUtils.DBTableNameToTitleCase(c.Name) + " < DateTime.Now  && c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " >= DateTime.Now.Subtract(new TimeSpan(0,5,0))\r\n");
						_sb.Append("					);\r\n");
					} else if(sColtype=="guid"){
						_sb.Append("//Skipping Guid column\r\n");
					} else {
						_sb.Append("\r\n				//oops; Unknown type encountered.\r\n\r\n");
					}
				}
			}			
			_sb.Append("			\r\n");
			_sb.Append("			}\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
		}

		private static void GetPopulateByDatalayerHelper(string oldClass, string newClass){
			if(_primaryKey != null){
				IDictionaryEnumerator enumUniqueKeys = _uniqueKeys.GetEnumerator();
				bool bNotFinished = true;
				while(enumUniqueKeys.MoveNext() & bNotFinished){
					IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;

					if(k!=null){
						if(k.Type != UniqueKeyTypeEnum.Unpecified){
							string name = StringUtils.DBTableNameToTitleCase(k.Name);
							string keyNameFromColumns = string.Empty;
							IDictionaryEnumerator enumKeyColumns = k.Columns.GetEnumerator();

							_sb.Append("				"+newClass+" = _dl." + _tableOptions.ClassName + "(");

							int i = 0;
							enumKeyColumns.Reset();
							while(enumKeyColumns.MoveNext()){
								IDBColumnInfo c = (IDBColumnInfo) enumKeyColumns.Value;
								if(i>0) _sb.Append(",");
								_sb.Append(oldClass+"."+ StringUtils.DBTableNameToTitleCase(c.Name));
								i++;
							}
							_sb.Append(");\r\n");
							bNotFinished = false; //we only wanted 1
						}
					}
				}
			}
		}

		private static void BuildContents(){ 
			DateTime now = DateTime.Now;
			_sb.Append("//***********************************************************\r\n");
			_sb.Append("//           THIS FILE WAS GENERATED BY A TOOL\r\n");
			_sb.Append("// \r\n");
			_sb.Append("// Filename: " + _testClassName + "\r\n");
			_sb.Append("// Generated at: " + now.ToShortDateString() + " " + now.ToShortTimeString() + "\r\n");
			_sb.Append("//***********************************************************\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("using System;\r\n");
			_sb.Append("using System.Threading;\r\n");
			_sb.Append("using System.Diagnostics;\r\n");
			_sb.Append("using System.Data.SqlClient;\r\n");
			_sb.Append("using NUnit.Framework;\r\n");
			_sb.Append("using " + _nameSpace + ".DBObjects;\r\n");
			_sb.Append("using " + _nameSpace + ";\r\n");
			_sb.Append("using Cybertivity.CacheLib;\r\n");
			_sb.Append("\r\n");
			_sb.Append("namespace " + _nameSpace + "{\r\n");
			_sb.Append("\r\n");
			_sb.Append("	/// <summary>\r\n");
			_sb.Append("	/// Uses the NUnit.Framework to test the  " + _tableOptions.ClassName + "  class\r\n");
			_sb.Append("	/// </summary>\r\n");
			_sb.Append("	/// \r\n");
			_sb.Append("	[TestFixture]\r\n");
			_sb.Append("	public class  " + _tableOptions.ClassName + "Test {\r\n");
			_sb.Append("\r\n");
			_sb.Append("		private static string _connString = string.Empty;\r\n");
			_sb.Append("		private static DataLayer _dl = null;\r\n");
			_sb.Append("		private int key1 = -1;\r\n");
			_sb.Append("		private int key2 = -1;\r\n");
			_sb.Append("\r\n");
			_sb.Append("		[SetUp]\r\n");
			_sb.Append("		public void SetUp() {\r\n");
			_sb.Append("			_connString = \"server=127.0.0.1;database="+_dbName+";integrated security=SSPI;\";\r\n");
			_sb.Append("			_dl = new DataLayer(_connString);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// After each test\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[TearDown]\r\n");
			_sb.Append("		public void TearDown() {\r\n");
			_sb.Append("\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");

			BuildDBLessTest();

			BuildInsertNewTest();

			BuildGetByDeleteByTests();

			BuildCheckPopulatedValues();
			
			BuildPopulateMembers();

			_sb.Append("\r\n");
			_sb.Append("	}\r\n");
			_sb.Append("}\r\n");
			_sb.Append("\r\n");

		}

		private static void TODO_DELETEME(){

			
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Populates a new " + _tableName + " manually; then populats from the databse;\r\n");
			_sb.Append("		/// Each field should have changed. \r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void CheckPopulatedValues2() {\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,3);\r\n");
			_sb.Append("			c1.Rowguid = new Guid(\"33333333333333333333333333333312\");\r\n");
			_sb.Append("\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Commit reported a successful insert but the  " + _tableOptions.ClassName + " Id was not updated\", \r\n");
			_sb.Append("				c1." + _tableOptions.ClassName + " Id != -1\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"Commit reported a successful insert but the populated flag returns false\", c1.PopulatedFromDatabase==true);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1 = null;\r\n");
			_sb.Append("			c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for CellPhone\", \r\n");
			_sb.Append("				c1.CellPhone.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for City\", \r\n");
			_sb.Append("				c1.City.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DateOfBirth\", \r\n");
			_sb.Append("				c1.DateOfBirth.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			/*Assertion.Assert(\r\n");
			_sb.Append("					\"Populate failed to set the correct value for Datetime\", \r\n");
			_sb.Append("					c1.Datetime.Trim() == \"2\"\r\n");
			_sb.Append("					);*/\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DriverLicNum\", \r\n");
			_sb.Append("				c1.DriverLicNum.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DriverLicState\", \r\n");
			_sb.Append("				c1.DriverLicState.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for FirstName\", \r\n");
			_sb.Append("				c1.FirstName.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Generation\", \r\n");
			_sb.Append("				c1.Generation.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Hmphone\", \r\n");
			_sb.Append("				c1.Hmphone.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for LastName\", \r\n");
			_sb.Append("				c1.LastName.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for MiddleName\", \r\n");
			_sb.Append("				c1.MiddleName.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Occupation\", \r\n");
			_sb.Append("				c1.OtherPhone.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Pager\", \r\n");
			_sb.Append("				c1.Pager.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Rowguid\", \r\n");
			_sb.Append("				c1.Rowguid.ToString().Trim() == \"12345678-9012-3456-7890-123456789012\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for SocialNum\", \r\n");
			_sb.Append("				c1.SocialNum.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for State\", \r\n");
			_sb.Append("				c1.State.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for StreetDirection\", \r\n");
			_sb.Append("				c1.StreetDirection.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for StreetNumber\", \r\n");
			_sb.Append("				c1.StreetNumber.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Suite\", \r\n");
			_sb.Append("				c1.Suite.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for TransNum\", \r\n");
			_sb.Append("				c1.TransNum.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Wkcity\", \r\n");
			_sb.Append("				c1.Wkcity.Trim() == \"2\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("	\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// populate prev, change, update, set null, populate, verify chsnges\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void Update() {\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("			Assertion.Assert(\"Populated flag returns false after populate\", c1.PopulatedFromDatabase==true);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			PopulateMembers(c1,4);\r\n");
			_sb.Append("			c1." + _tableOptions.ClassName + " Id = key1;\r\n");
			_sb.Append("			c1.Rowguid = new Guid(\"44444444444444444444444444444412\");\r\n");
			_sb.Append("			c1.Commit();\r\n");
			_sb.Append("			Assertion.Assert(\"Populated flag returns false after commit\", c1.PopulatedFromDatabase==true);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1 = null;\r\n");
			_sb.Append("			c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for CellPhone\", \r\n");
			_sb.Append("				c1.CellPhone.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for City\", \r\n");
			_sb.Append("				c1.City.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DateOfBirth\", \r\n");
			_sb.Append("				c1.DateOfBirth.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			/*Assertion.Assert(\r\n");
			_sb.Append("					\"Populate failed to set the correct value for Datetime\", \r\n");
			_sb.Append("					c1.Datetime.Trim() == \"4\"\r\n");
			_sb.Append("					);*/\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DriverLicNum\", \r\n");
			_sb.Append("				c1.DriverLicNum.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for DriverLicState\", \r\n");
			_sb.Append("				c1.DriverLicState.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for FirstName\", \r\n");
			_sb.Append("				c1.FirstName.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Generation\", \r\n");
			_sb.Append("				c1.Generation.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Hmphone\", \r\n");
			_sb.Append("				c1.Hmphone.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for LastName\", \r\n");
			_sb.Append("				c1.LastName.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for MiddleName\", \r\n");
			_sb.Append("				c1.MiddleName.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Occupation\", \r\n");
			_sb.Append("				c1.OtherPhone.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Pager\", \r\n");
			_sb.Append("				c1.Pager.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Rowguid\", \r\n");
			_sb.Append("				c1.Rowguid.ToString().Trim() == \"44444444-4444-4444-4444-444444444412\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for SocialNum\", \r\n");
			_sb.Append("				c1.SocialNum.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for State\", \r\n");
			_sb.Append("				c1.State.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for StreetDirection\", \r\n");
			_sb.Append("				c1.StreetDirection.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for StreetNumber\", \r\n");
			_sb.Append("				c1.StreetNumber.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Suite\", \r\n");
			_sb.Append("				c1.Suite.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for TransNum\", \r\n");
			_sb.Append("				c1.TransNum.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("			Assertion.Assert(\r\n");
			_sb.Append("				\"Populate failed to set the correct value for Wkcity\", \r\n");
			_sb.Append("				c1.Wkcity.Trim() == \"4\"\r\n");
			_sb.Append("				);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void Collections() {\r\n");
			_sb.Append("			// " + _tableOptions.ClassName + " Collection col = new  " + _tableOptions.ClassName + " Collection();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			SqlCommand com = new SqlCommand(\"select top 10 * from " + _tableName + "\",_dl.Connection);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " Collection col =  " + _tableOptions.ClassName + " Collection.GetBySqlCommand(com, _dl);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"The collection failed to populate 10 rows.  Is the table empty?\", col.Count>0);\r\n");
			_sb.Append("			Assertion.Assert(\"The collection failed to populate 10 rows.  Does the table have less than 10?\", col.Count>=10);\r\n");
			_sb.Append("			Assertion.Assert(\"The collection populates more than 10 rows.\", col.Count<=10);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// This test creates a cache with maxItems set to 2.  Then it inserts\r\n");
			_sb.Append("		/// 3 objects; There should only be 2 in the cache.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void MaxEntriesCacheTest(){\r\n");
			_sb.Append("\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = false;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			//create " + _tableName + "es\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c2 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c2,8);\r\n");
			_sb.Append("			success = c2.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c3 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c3,7);\r\n");
			_sb.Append("			success = c3.Commit();\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			Assertion.Assert(\"maxEntries not being respected when in Standard mode!\",  " + _tableOptions.ClassName + " .Cache.Count<=2);\r\n");
			_sb.Append("			Assertion.Assert(\"maxEntries did not equal 2!  It was: \" +  " + _tableOptions.ClassName + " .Cache.Count,  " + _tableOptions.ClassName + " .Cache.Count==2);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c2.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c3.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Sames as MaxEntriesCacheTest except UsePopularCaching is turned on.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void maxEntriesPopularTest(){\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c2 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c2,8);\r\n");
			_sb.Append("			success = c2.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c3 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c3,7);\r\n");
			_sb.Append("			success = c3.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"maxEntries not being respected when in Popular mode!\",  " + _tableOptions.ClassName + " .Cache.Count<=2);\r\n");
			_sb.Append("			Assertion.Assert(\"maxEntries did not equal 2!  It was: \" +  " + _tableOptions.ClassName + " .Cache.Count,  " + _tableOptions.ClassName + " .Cache.Count==2);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c2.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c3.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// This test sets the maxEntries to 2, fills the cache with 2 objects, \r\n");
			_sb.Append("		/// queries them (raising their popularity) and then tries to add another one that has \r\n");
			_sb.Append("		/// never been queried.  Since the cache is full of more popular items, it should not\r\n");
			_sb.Append("		/// add the new one.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void AddingUnPopularObjectTest(){\r\n");
			_sb.Append("\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c2 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c2,8);\r\n");
			_sb.Append("			success = c2.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			//cache queries\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c3 = _dl." + _tableOptions.ClassName + " (c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c4 = _dl." + _tableOptions.ClassName + " (c2." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c5 = _dl." + _tableOptions.ClassName + " (c2." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c6 = _dl." + _tableOptions.ClassName + " (c2." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			//add one with no popularity\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c7 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c7,6);\r\n");
			_sb.Append("			success = c7.Commit();\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			object o =  " + _tableOptions.ClassName + " .Cache.QueryCache(c7. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"A less popular object was incorrectly added to the cache!\", o==null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c2.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c3.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c4.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c5.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c6.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c7.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// This test adds 2 items to a cache that can only hold 2 items.  Then a third\r\n");
			_sb.Append("		/// is created, but not added to the cache.  We query it a few times to make sure\r\n");
			_sb.Append("		/// it is more popular than anything in the cache and then add it.  It should\r\n");
			_sb.Append("		/// be added and bump one of the less popular objects.\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void AddingPopularObjectTest(){\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c2 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c2,8);\r\n");
			_sb.Append("			success = c2.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c3 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c3,7);\r\n");
			_sb.Append("			success = c3.Commit();\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			//query the cache for the uncached object\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c4 = _dl." + _tableOptions.ClassName + " (c3. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c5 = _dl." + _tableOptions.ClassName + " (c3. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c6 = _dl." + _tableOptions.ClassName + " (c3. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c7 = _dl." + _tableOptions.ClassName + " (c3. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			success = c3.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			object o =  " + _tableOptions.ClassName + " .Cache.QueryCache(c3. " + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"A more popular object failed to be added to the cache!\", o!=null);\r\n");
			_sb.Append("			Assertion.Assert(\" Egad! There should be exactly 2 items in the cache!\",  " + _tableOptions.ClassName + " .Cache.Count==2);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c2.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("			c3.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Checks to see if caching is really disabled\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void AddingToDisabledCacheTest(){\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			object o =  " + _tableOptions.ClassName + " .Cache.QueryCache(c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"Cached occured while disabled!!\", o==null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void QueryingFromDisabledCacheTest(){\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 10; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = false;\r\n");
			_sb.Append("			object obj =  " + _tableOptions.ClassName + " .Cache.QueryCache(c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			Assertion.Assert(\"Cache query occured while disabled!!\", obj == null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			obj =  " + _tableOptions.ClassName + " .Cache.QueryCache(c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			Assertion.Assert(\"Cache query failed after being re-enabled!!\", obj != null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Adds an object to the cache, flushes the cache, and makes sure we can not \r\n");
			_sb.Append("		/// retrieve the cached object\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void flushTest(){\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 1; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 2;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = false;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .FlushCache();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			object obj =  " + _tableOptions.ClassName + " .Cache.QueryCache(c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"Flush failed!\", obj==null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("/*\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Tests adding an object and retrieving it from the cache after it has became stale;\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void staleTest() {\r\n");
			_sb.Append("			CacheConfiguration.EnableUserCacheConfiguration = false;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .CacheEnabled = true;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxLifeOfUnusedCachedObjects = 1; \r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .MaxItemsCached = 5;\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + " .UsePopularCaching = true;\r\n");
			_sb.Append("\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " ();\r\n");
			_sb.Append("			PopulateMembers(c1,9);\r\n");
			_sb.Append("			bool success = c1.Commit();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Trace.WriteLine(\"Falling asleep for a 1 minute to test stale objects...\");\r\n");
			_sb.Append("			Thread.Sleep(60100); //a little more than a minute\r\n");
			_sb.Append("\r\n");
			_sb.Append("			object obj =  " + _tableOptions.ClassName + " .Cache.QueryCache(c1." + _tableOptions.ClassName + " Id);\r\n");
			_sb.Append("			Assertion.Assert(\"Stale object was not removed!\", obj==null);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("		}*/\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Populate previous and deletes it using the " + _tableName + "id, then verifies that\r\n");
			_sb.Append("		/// it is deleted. This is also necessary to delete the rowguid we specified  \r\n");
			_sb.Append("		/// above or the test will fail the next time it is ran\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void DeleteBy " + _tableOptions.ClassName + " Id() {\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("			c1.DeleteBy " + _tableOptions.ClassName + " Id();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1 = null;\r\n");
			_sb.Append("			c1 = _dl." + _tableOptions.ClassName + " (key1);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"The deleted row was populated from the database;\", c1.PopulatedFromDatabase==false);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
			_sb.Append("		/// <summary>\r\n");
			_sb.Append("		/// Populate previous and deletes it using the rowguid, then verifies that\r\n");
			_sb.Append("		/// it is deleted. This is also necessary to delete the rowguid we specified  \r\n");
			_sb.Append("		/// above or the test will fail the next time it is ran\r\n");
			_sb.Append("		/// </summary>\r\n");
			_sb.Append("		[Test]\r\n");
			_sb.Append("		public void DeleteByRowguid() {\r\n");
			_sb.Append("			\r\n");
			_sb.Append("			 " + _tableOptions.ClassName + "  c1 = _dl." + _tableOptions.ClassName + " (key2);\r\n");
			_sb.Append("			c1.DeleteByRowguid();\r\n");
			_sb.Append("\r\n");
			_sb.Append("			c1 = null;\r\n");
			_sb.Append("			c1 = _dl." + _tableOptions.ClassName + " (key2);\r\n");
			_sb.Append("\r\n");
			_sb.Append("			Assertion.Assert(\"The deleted row was populated from the database;\", c1.PopulatedFromDatabase==false);\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
		}

		private static void BuildPopulateMembers(){
			_sb.Append("		private void PopulateMembers( " + _tableOptions.ClassName + "  c1, int i){\r\n");
			_sb.Append("			string intString = Convert.ToString(i);\r\n");

			IDictionaryEnumerator enumColumns = _columns.GetEnumerator();
			while(enumColumns.MoveNext()){
				IDBColumnInfo c = (IDBColumnInfo) enumColumns.Value;
				string sColtype = CodeGenerationManager.ResolveSqlDataTypeToDotNetTypes(c.DataType.Name).ToLower();
				if(sColtype=="string"){
					_sb.Append("			c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = intString;\r\n");
				}else if( (sColtype=="int16") ||
					(sColtype=="int32") ||
					(sColtype=="int64") ||
					(sColtype=="byte") ){
					_sb.Append("			c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = (Byte) i;\r\n");
				} else if( (sColtype=="decimal") ||
					(sColtype=="single") ||
					(sColtype=="double") ){
					_sb.Append("			c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = (Single) i;\r\n");
				} else if(sColtype=="boolean"){
					_sb.Append("			if(i%2==0){\r\n");
					_sb.Append("				c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = true;\r\n");
					_sb.Append("			}else{\r\n");
					_sb.Append("					c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = false;\r\n");
					_sb.Append("			}\r\n");
				} else if(sColtype=="datetime"){
					_sb.Append("			c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = DateTime.Now;\r\n");
				} else if(sColtype=="guid"){
					_sb.Append("			c1." + StringUtils.DBTableNameToTitleCase(c.Name) + " = Guid.NewGuid();\r\n");
				} else {
					_sb.Append("			//oops; Unknown type encountered in column " + StringUtils.DBTableNameToTitleCase(c.Name) + ": " + sColtype + "\r\n");
				}

				/*
						return "byte[]"; 
				*/				 
			}


			//_sb.Append("			c1." + _tableOptions.ClassName + " Id = -i;\r\n");
			_sb.Append("\r\n");
			_sb.Append("		}\r\n");
			_sb.Append("\r\n");
		}
	}
}

