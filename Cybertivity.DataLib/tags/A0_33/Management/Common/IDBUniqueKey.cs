using System;

namespace Cybertivity.Data.Management.Common
{
	/// <summary>
	/// An enumeration used with IDBUniqueKey implementations to identify
	/// the type of key that is represented.
	/// </summary>
	public enum UniqueKeyTypeEnum
	{
		Unpecified,
		PrimaryKey,
		UniqueConstraint,
		UniqueIndex
	}
	
	/// <summary>
	/// An interface to be implemented by platform-specific UniqueKey classes
	/// so they can be used with applications designed to work with the generic
	/// interfaces in the Cybertifity.Data.Common namespace.
	/// </summary>
	public interface IDBUniqueKey
	{
		string Name {get;}
		UniqueKeyTypeEnum Type {get;}
		DBColumnInfoCollection Columns {get;}
	}
}
