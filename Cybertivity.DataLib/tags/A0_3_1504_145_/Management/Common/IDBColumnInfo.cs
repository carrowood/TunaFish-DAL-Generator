using System;
using System.Data;

namespace Cybertivity.Data.Management.Common
{
	/// <summary>
	/// An interface to be implemented by platform-specific ColumnInfo classes
	/// so they can be used with applications designed to work with the generic
	/// interfaces in the Cybertifity.Data.Common namespace.
	/// </summary>
	public interface IDBColumnInfo
	{
		string Name {get;}
		int Ordinal {get;}
		Type DataType {get;}
		SqlDbType SqlDataType{get;}
		bool IsNullable {get;}
		object DefaultValue {get;}
		bool IsIdentity{get;}

		//this should return a -1 if it is N/A or null
		int MaxLength {get;}
	}
}
