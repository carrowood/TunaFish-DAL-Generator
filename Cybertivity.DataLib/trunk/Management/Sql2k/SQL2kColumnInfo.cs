using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k
{
	/// <summary>
	/// A SQL Server 2000 implementation of the IDBColumnInfo interface
	/// </summary>
	[Serializable]
	public class Sql2kColumnInfo : IDBColumnInfo
	{
		protected string _name = null;
		protected Int32 _ordinal = 0;
		protected System.Type _dataType = null;
		protected SqlDbType _sqlType = SqlDbType.Variant;
		protected bool _isNullable = true;
		protected object _defaultValue = null;
		protected int _maxLength = -1;
		protected bool _IsIdentity = false;
		protected bool _IsComputed = false;
		protected bool _IsRowGuidCol = false;

		internal Sql2kColumnInfo
			(string ColumnName,
			Int32 Ordinal,
			Type DataType,
			SqlDbType SqlType,
			bool IsNullable,
			object DefaultValue,
			int MaxLength,
			bool bIsIdentity)
		{
			SetValues(ColumnName,
				Ordinal,
				DataType,
				SqlType,
				IsNullable,
				DefaultValue,
				MaxLength,
				bIsIdentity);
		}

		internal Sql2kColumnInfo
			(string ColumnName,
			Int32 Ordinal,
			Type DataType,
			SqlDbType SqlType,
			bool IsNullable,
			object DefaultValue,
			int MaxLength ) {
			SetValues(ColumnName,
				Ordinal,
				DataType,
				SqlType,
				IsNullable,
				DefaultValue,
				MaxLength,
				false);
		}

		private void SetValues
			(string Name,
			Int32 Ordinal,
			Type DataType,
			SqlDbType SqlType,
			bool IsNullable,
			object DefaultValue,
			int MaxLength,
			bool bIsIdentity)
		{
			if (Name == null)
				throw new ArgumentNullException("ColumnName");
			if (DataType == null)
				throw new ArgumentNullException("ColumnDataType");

			this._name = Name;
			this._ordinal = Ordinal;
			this._dataType = DataType;
			this._sqlType = SqlType;
			this._isNullable = IsNullable;
			this._defaultValue = DefaultValue;
			this._maxLength = MaxLength;
			this._IsIdentity = bIsIdentity;
		}
#region " Interface Implementations "
		string IDBColumnInfo.Name {get{return this.Name;}}
		int IDBColumnInfo.Ordinal {get{return this.Ordinal;}}
		Type IDBColumnInfo.DataType {get{return this.DataType;}}
		SqlDbType IDBColumnInfo.SqlDataType{get{return this.SqlType;}}
		bool IDBColumnInfo.IsNullable {get{return this.IsNullable;}}
		object IDBColumnInfo.DefaultValue {get{return this.DefaultValue;}}
		int IDBColumnInfo.MaxLength {get{return this._maxLength;}}
		bool IDBColumnInfo.IsIdentity {get{return this._IsIdentity;}}
#endregion

		public virtual string Name {get{return _name;}}
		public virtual Int32 Ordinal {get{return _ordinal;}}
		public virtual Type DataType {get{return _dataType;}}
		public virtual SqlDbType SqlType {get{return _sqlType;}}
		public virtual bool IsNullable {get{return _isNullable;}}
		public virtual object DefaultValue {get{return _defaultValue;}}
		public virtual int MaxLength {get{return _maxLength;}}
		public virtual bool IsIdentity {get{return _IsIdentity;}}


		public bool IsComputed {
			get{return _IsComputed;}
			set{_IsComputed=value;}
		}

		public bool IsRowGuidCol {
			get{return _IsRowGuidCol;}
			set{_IsRowGuidCol=value;}
		}

		internal protected void  SetIdentity(bool bIdentity){ _IsIdentity = bIdentity;}

	}
}
