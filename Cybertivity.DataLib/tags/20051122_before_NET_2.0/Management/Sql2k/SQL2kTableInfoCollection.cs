using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the DBTableInfoCollection class
	/// </summary>
	[Serializable]
	public class Sql2kTableInfoCollection : DBTableInfoCollection
	{
		internal Sql2kTableInfoCollection()
			: base()
		{
		}

		public new virtual Sql2kTableInfo this[string key]
		{get {return (Sql2kTableInfo)base[key];}}
	}
}
