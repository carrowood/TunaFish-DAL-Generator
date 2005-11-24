	using System;
	using System.Text;
	using System.IO;
	using System.Collections;
	using Cybertivity.Data.Management.Common;
	using Cybertivity.DAL.Generator.CodeGen;
	using Cybertivity.DAL.Generator;


	namespace Cybertivity.DAL.Generator.CodeGen{
        enum Days {Sat, Sun, Mon, Tue, Wed, Thu, Fri};

        internal enum TargetFramework{v1_1, v2_0};

		internal class CodeGenerationManager{
			private string _nameSpace = string.Empty;
			private string _dbName = null;
			private string _dbServer = null;
			private string _outdir = "C:\\";
			private bool _generateVBNet = false;
			private bool _generateCSharp = false;
			private TableOptionsCollection _toCol = null;
			private DBTableInfoCollection _tableInfoCol = null;
			private bool _useCaching = true;
			private string _storedProcText = string.Empty;
            private TargetFramework _targetFramework = TargetFramework.v2_0;


			internal CodeGenerationManager(TableOptionsCollection toCol, DBTableInfoCollection tableInfoCol, string dbName)	{
				_toCol = toCol;
				_dbName = dbName;
				_tableInfoCol = tableInfoCol;
				_useCaching = true;
			}

			internal void GenerateCode(){
				_nameSpace = _nameSpace + ".DataLayer";
				createDirectory(_outdir, _nameSpace);
				createDirectory(_outdir, _nameSpace);
				createDirectory(_outdir, "Tests");
				createDirectory(_outdir + "\\" + _nameSpace, "SQL");
				createDirectory(_outdir + "\\" + _nameSpace + "\\DBObjects\\", "BaseClasses");
				GenerateBaseClasses(_outdir + _nameSpace  + "\\DBObjects\\BaseClasses\\");
				GenerateUserClasses(_outdir + _nameSpace + "\\DBObjects\\");
				GenerateCollectionClasses(_outdir + _nameSpace  + "\\DBObjects\\");
				GenerateDataLayerClass(_outdir + _nameSpace + "\\");
				GenerateDataLayerExceptionClass(_outdir + _nameSpace + "\\");
				//GenerateDBObjectCacheClass(_outdir + _nameSpace + "\\");
				GenerateTestClasses(_outdir + "Tests");
				GenerateSql(_outdir + _nameSpace + "\\SQL");
			}




			#region Generate Classes

			private void GenerateSql(string outdir){
				string fileName = _outdir + _nameSpace + "\\SQL\\" + "stored_procs.sql";
				if(File.Exists(fileName)) File.Delete(fileName);

				for(int i=0; i<_toCol.Count; i++){
					TableOptions to = _toCol.GetByIndex(i);
					if(to.GenBaseClass){
						IDBTableInfo table = _tableInfoCol[to.Name];

						SQLWriter.Generate(outdir,to, 
							table, _nameSpace, _dbName, _useCaching, fileName,_storedProcText);
					}
				}
			}

			private void GenerateBaseClasses(string outdir){
				for(int i=0; i<_toCol.Count; i++){
					TableOptions to = _toCol.GetByIndex(i);
					if(to.GenBaseClass){
						IDBTableInfo table = _tableInfoCol[to.Name];

						//IDBUniqueKey primaryKey = CodeGenerationManager.FindPrimaryKey(table.UniqueKeys);
						//if(_primaryKey != null){
							BaseClassWriter.Generate(outdir,to, 
								table, _nameSpace, _dbName, _useCaching, _storedProcText, _targetFramework);
						//}
					}
				}
			}

			private void GenerateTestClasses(string outdir){
				for(int i=0; i<_toCol.Count; i++){
					TableOptions to = _toCol.GetByIndex(i);
					if(to.GenBaseClass){
						IDBTableInfo table = _tableInfoCol[to.Name];

						IDBUniqueKey primaryKey = CodeGenerationManager.FindPrimaryKey(table.UniqueKeys);
						if(primaryKey != null){
						TestWriter.Generate(outdir,to, 
							table, _nameSpace, _dbName, _useCaching, _dbServer);
						}
					}
				}
			}


			private void GenerateUserClasses(string outdir){
				for(int i=0; i<_toCol.Count; i++){
					TableOptions to = _toCol.GetByIndex(i);
					if(to.GenUserClass){
						IDBTableInfo table = _tableInfoCol[to.Name];

						//IDBUniqueKey primaryKey = CodeGenerationManager.FindPrimaryKey(table.UniqueKeys);
						//if(_primaryKey != null){
							UserClassWriter.Generate(outdir,to, 
								table, _nameSpace, _dbName, _useCaching);
						//}
					}
				}
			}

			//private void GenerateDBObjectCacheClass(string outdir){
				//DBObjectCacheWriter.Generate(outdir, _nameSpace, _dbName, _useCaching);

			//}

			private void GenerateDataLayerExceptionClass(string outdir){
				DataLayerExceptionWriter.Generate(outdir, _nameSpace, _dbName, _useCaching);

			}

			private void GenerateDataLayerClass(string outdir){
				DataLayerWriter.Generate(
					_toCol, 
					_tableInfoCol, 
					outdir, 
					_nameSpace, 
					_dbName, 
					_useCaching,
                    _targetFramework);

			}

			private void GenerateCollectionClasses(string outdir){
				for(int i=0; i<_toCol.Count; i++){
					TableOptions to = _toCol.GetByIndex(i);
					if(to.GenUserClass){
						IDBTableInfo table = _tableInfoCol[to.Name];

						//IDBUniqueKey primaryKey = CodeGenerationManager.FindPrimaryKey(table.UniqueKeys);
						//if(_primaryKey != null){
							CollectionWriter.Generate(outdir,to, 
								table, _nameSpace, _dbName, _useCaching);
						//}
					}
				}
			}

			#endregion Generate Classes

		

			private static void createDirectory(string dir, string subDir) {
				DirectoryInfo dirInfo = new DirectoryInfo(dir);
				try {
					dirInfo.CreateSubdirectory(subDir);
				}
				catch(IOException e) {
					throw new Exception("CodeGenerationManager.createDirectory: IOException: " + e.Message);
				}
			}

			internal static string ResolveSqlDataTypeToDotNetTypes(string TypeName) {
				switch (TypeName.Trim()) {
					case "SqlBoolean":
						return "Boolean";
					case "SqlByte":
						return "Byte";
					case "SqlInt16":
						return "Int16";
					case "SqlInt32":
						return "Int32";
					case "SqlInt64":
						return "Int64";
					case "SqlDecimal":
						return "Decimal";
					case "SqlMoney":
						return "Decimal";
					case "SqlDouble":
						return "Double";
					case "SqlSingle":
						return "Single";
					case "SqlDateTime":
						return "DateTime";
					case "SqlString":
						return "String";
					case "SqlBinary":
						return "Byte[]"; 
					case "SqlGuid":
						return "Guid";
				}
				return null;
			}


			internal static IDBUniqueKey FindPrimaryKey(DBUniqueKeyCollection uniqueKeys){
				//assumes only one primary key
				if(uniqueKeys!=null){
					IDictionaryEnumerator enumUniqueKeys = uniqueKeys.GetEnumerator();
					for(int j=0; j<uniqueKeys.Count; j++){
						enumUniqueKeys.MoveNext();
						IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;
						if(k.Type == UniqueKeyTypeEnum.PrimaryKey){
							return k;
						}
					}
				}
				return null;
			}

			internal static IDBUniqueKey GetFirstUniqueKey(DBUniqueKeyCollection uniqueKeys){
				if(uniqueKeys!=null){
					IDictionaryEnumerator enumUniqueKeys = uniqueKeys.GetEnumerator();
                    if(enumUniqueKeys.MoveNext()){
                        IDBUniqueKey k = (IDBUniqueKey) enumUniqueKeys.Value;
						return k;
                    }
				}
				return null;
			}

			internal static bool HasPrimaryOrUniqueKey(DBUniqueKeyCollection uniqueKeys){
				//we must have either a primary key or at least one unique key
				IDBUniqueKey key = GetPrimaryOrUniqueKey(uniqueKeys);
				if(key==null){
					return false;
				}else{
					return true;
				}
			}

			internal static IDBUniqueKey GetPrimaryOrUniqueKey(DBUniqueKeyCollection uniqueKeys){
				//will return the primary key if it exists; if not it will
				//return the first unique key it gets; If there are none, null is returned
				IDBUniqueKey key = FindPrimaryKey(uniqueKeys);
				if(key==null){
					key = GetFirstUniqueKey(uniqueKeys);
				}
				return key;
			}

			internal static string GenerateHeader(){
				DateTime now = DateTime.Now;
				StringBuilder sb  = new StringBuilder();
				sb.Append("//***********************************************************\n");
				sb.Append("//           THIS FILE WAS GENERATED BY A TOOL\n");
				sb.Append("//             (Assembly Version "+CodeGenerationManager.GetAssemblyVersion() +")\r\n");
				sb.Append("// \n");
				sb.Append("// Filename: file.Name" + string.Empty + "\n");
				sb.Append("// Generated at: " + now.ToShortDateString() + " " + now.ToShortTimeString() + "\n");
				//sb.Append("//");
				sb.Append("//***********************************************************\n");
				return sb.ToString();
			}

			internal static string GetAssemblyVersion(){
				Version vs = new Version( System.Windows.Forms.Application.ProductVersion );
				return vs.ToString(4);
			}

			#region Properties
			internal string NameSpace{
				get{ return _nameSpace ;}
				set{ _nameSpace = value ;}
			}

			internal string StoredProcText{
				get{ return _storedProcText ;}
				set{ _storedProcText = value ;}
			}

			internal string DBServer{
				get{ return _dbServer ;}
				set{ _dbServer = value ;}
			}

			internal string OutputDirectory{
				get{ return _outdir ;}
				set{ _outdir = value ;}
			}

			internal bool GenerateVBNet{
				get{ return _generateVBNet ;}
				set{ _generateVBNet = value ;}
			}

			internal bool GenerateCSharp{
				get{ return _generateCSharp ;}
				set{ _generateCSharp = value ;}
			}

            internal TargetFramework TargetFramework {
                get { return _targetFramework; }
                set { _targetFramework = value; }
            }
			#endregion Properties
		}
	}
