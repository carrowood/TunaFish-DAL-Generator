using System;
using System.IO;
using System.Collections;
using Cybertivity.CodeGen;
using Cybertivity.CodeGen.Common;
using Cybertivity.Data.Management.Common;
using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.TunaFish{

	internal class CodeGenerationManager{
		private string _nameSpace = "";
		private string _dbName = null;
		private string _outdir = "C:\\";
		private bool _generateVBNet = false;
		private bool _generateCSharp = false;
		private TableOptionsCollection _toCol = null;
		private Hashtable _dbClasses = new Hashtable();
		private Sql2kTableInfoCollection _tableInfoCol = null;


		internal CodeGenerationManager(ref TableOptionsCollection toCol, Sql2kTableInfoCollection tableInfoCol, string dbName)	{
			_toCol = toCol;
			_dbName = dbName;
			_tableInfoCol = tableInfoCol;
		}

		internal String NameSpace{
			get{ return _nameSpace ;}
			set{ _nameSpace = value ;}
		}

		internal String OutputDirectory{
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

		private void WriteFiles(){
			createDirectory(_outdir, _nameSpace);
			WriteDBClassFiles();
		}

		private void WriteDBClassFiles(){
			createDirectory(_outdir + "\\" + _nameSpace, "DBClasses");
			CodeGenerator codegen = new CodeGenerator();
			IDictionaryEnumerator e = _dbClasses.GetEnumerator();
			for(int i=0; i<_dbClasses.Count; i++){
				e.MoveNext();
				CodeFile file = (CodeFile) e.Value;
				codegen.AddFile(file);
				System.Windows.Forms.Application.DoEvents();
			}
			if(_generateCSharp){
				codegen.Generate(LanguageType.CSharp);
			}
		}

		internal void GenerateCode(){
			GenerateDBClasses(_outdir + _nameSpace + "\\DBClasses\\");

			WriteFiles();
		}

		private void GenerateDBClasses(string outdir){
			for(int i=0; i<_toCol.Count; i++){
				TableOptions to = _toCol.GetByIndex(i);
				if(to.GenDBClass){
					CodeFile file = new CodeFile(outdir + to.ClassName);
					file.AddImport("System");
					file.AddImport("System.Data");
					file.AddImport("System.Data.SqlClient");
					file.AddImport("System.Data.SqlTypes");
					file.AddImport("Cache = Cybertivity.Cache");
					//file.AddImport("log4net");

					Class thisClass = new Class(_nameSpace + ".DataLayer.DBClasses","DB" + to.ClassName);
					thisClass.AddInterface("Cache.ICacheable");
					thisClass.Abstract = true;
					thisClass.Access = AccessModifierType.Public;
					thisClass.AppendDocumentationBlock("Data class for manipulating data from/for the "+ to.Name +" table");
					thisClass.AppendDocumentationBlock("on the "+ _dbName +" database.");
					thisClass.AppendDocumentationBlock("");
					thisClass.AppendDocumentationBlock("Designed for use with the Cybertivity CacheManager");

					///TODO: MAKE THESE VALUES CONFIGURABLE
					thisClass.AppendAttributes("Cache.MaxCount","100");
					thisClass.AppendAttributes("StaleInterval","5");
					thisClass.AppendAttributes("Cache.PopularCaching","true");

					Class innerClass1 = new Class(to.ClassName + "Data");
					innerClass1.Access = AccessModifierType.Protected;
					
					IDBTableInfo tables = _tableInfoCol[to.Name];
					
					DBColumnInfoCollection columns =  tables.ColumnInfos;
					
					//create/add members for inner class
					IDictionaryEnumerator e = columns.GetEnumerator();
					for(int j=0; j<columns.Count; j++){
						e.MoveNext();
						IDBColumnInfo column = (IDBColumnInfo) e.Value;
						Member inner1member1 = new Member(
							column.DataType.Name,
							"_" + StringUtils.FirstCharToLowerCase(StringUtils.DBTableNameToTitleCase(column.Name)),
							column.DataType.Name + ".Null",
							AccessModifierType.Public);
						innerClass1.AddMember(inner1member1);
					}

					//create members for outer class
					Member m1 = new Member("SqlConnection","_conn","null",AccessModifierType.Protected);
					Member m2 = new Member(to.ClassName + "Data","_data","new " + to.ClassName + "Data()",AccessModifierType.Protected);

					//create/add properties for outer class
					IDictionaryEnumerator e2 = columns.GetEnumerator();
					for(int k=0; k<columns.Count; k++){
						e2.MoveNext();
						IDBColumnInfo column = (IDBColumnInfo) e2.Value;
						string localMemberName = "_" + StringUtils.DBTableNameToCamelCase(column.Name);
						Property p = new Property(
							StringUtils.DBTableNameToTitleCase(column.Name),
							column.DataType.UnderlyingSystemType.Name,
							AccessModifierType.Public);
						p.AppendGetterCodeBlock("return this._data." + localMemberName + ";",LanguageType.CSharp);
						p.AppendGetterCodeBlock("return this._data." + localMemberName + ";",LanguageType.VBNet);
						p.AppendSetterCodeBlock("this._data." + localMemberName + " = value;",LanguageType.CSharp);
						p.AppendSetterCodeBlock("this._data." + localMemberName + " = value;",LanguageType.VBNet);
						thisClass.AddProperty(p);
					}

					//add inner classes
					thisClass.AddInnerClass(innerClass1);
					//add members
					thisClass.AddMember(m1);
					thisClass.AddMember(m2);

					file.AddClass(thisClass);
					_dbClasses.Add(to.ClassName,file);
				}
			}
		}

		private static void createDirectory(string dir, string subDir) {
			DirectoryInfo dirInfo = new DirectoryInfo(dir);
//			try {
				dirInfo.CreateSubdirectory(subDir);
//			}
//			catch(IOException e) {
//				throw new TunaFishException("CSharpWriter.createDirectory: IOException: " + e.Message);
//			}
		}
	}
}
