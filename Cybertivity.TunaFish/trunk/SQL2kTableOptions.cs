using System;
using Cybertivity.Data.Management.Sql2k;

namespace Cybertivity.DAL.Generator
{
	/// <summary>
	/// Summary description for SQL2kTableOptions.
	/// </summary>
	[Serializable]
	internal class SQL2kTableOptions : TableOptions {

		protected Sql2kLockingHintsForSelect _lockingHintsForSelect = Sql2kLockingHintsForSelect.Unspecified;
		protected Sql2kLockingHintsForNonSelect _lockingHintsForInsert = Sql2kLockingHintsForNonSelect.Unspecified;
		protected Sql2kLockingHintsForNonSelect _lockingHintsForUpdate = Sql2kLockingHintsForNonSelect.Unspecified;
		protected Sql2kLockingHintsForNonSelect _lockingHintsForDelete = Sql2kLockingHintsForNonSelect.Unspecified;

		public SQL2kTableOptions(string TableName) : base(TableName){}

		public SQL2kTableOptions
			(string TableName,
				string ClassName,
				bool GenDBClass,
				bool GenDotNetClass,
				bool GenUserClass,
				bool GenCollectionClass) 
			: base(TableName, 
				ClassName, 
				GenDBClass, 
				GenDotNetClass, 
				GenUserClass, 
				GenCollectionClass) {}

		public Sql2kLockingHintsForSelect LockingHintsForSelect {
			get{return this._lockingHintsForSelect;}
			set{this._lockingHintsForSelect=value;}
		}

		public Sql2kLockingHintsForNonSelect LockingHintsForInsert {
			get{return this._lockingHintsForInsert;}
			set{this._lockingHintsForInsert=value;}
		}

		public Sql2kLockingHintsForNonSelect LockingHintsForUpdate {
			get{return this._lockingHintsForUpdate;}
			set{this._lockingHintsForUpdate=value;}
		}

		public Sql2kLockingHintsForNonSelect LockingHintsForDelete {
			get{return this._lockingHintsForDelete;}
			set{this._lockingHintsForDelete=value;}
		}

	}
}
