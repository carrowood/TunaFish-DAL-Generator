using System;

namespace Cybertivity.Data.Management.Common
{
	/// <summary>
	/// An interface to be implemented by platform-specific TableInfo classes
	/// so they can be used with applications designed to work with the generic
	/// interfaces in the Cybertifity.Data.Common namespace.
	/// </summary>
	public interface IDBTableInfo
	{
		string TableName {get;}
		DBColumnInfoCollection ColumnInfos {get;}
		DBUniqueKeyCollection UniqueKeys{get;}
	}
}
