using System;
using Cybertivity.CodeGen;
using Cybertivity.CodeGen.Common;
using System.Collections;
using Cybertivity.TunaFish;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.TunaFish.Code
{
	/// <summary>
	/// 
	/// </summary>
	public class UserClassCode
	{
		internal static CodeFile Generate(ref string outdir, ref TableOptions to, ref IDBTableInfo table, ref string namespc, ref string dbName) {
			CodeFile file = new CodeFile(outdir + to.ClassName);
			file.AddImport("System");
			file.AddImport("System.Data");
			file.AddImport("System.Data.SqlClient");

			Class thisClass = createOuterClass(ref to, ref table, ref namespc, ref dbName);
			file.AddClass(thisClass);
			return file;
		}

		private static Class createOuterClass(ref TableOptions to, ref IDBTableInfo table, ref string namespc, ref string dbName){
			Class outterClass = new Class(namespc + ".DataLayer",to.ClassName);
			outterClass.AddInterface(namespc + ".DataLayer.NetClasses.Net_AlertConfig");
			outterClass.Abstract = true;
			outterClass.Access = AccessModifierType.Public;

			return outterClass;
		}
	}
}
