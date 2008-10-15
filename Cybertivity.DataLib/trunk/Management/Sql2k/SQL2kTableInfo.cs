using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

using Cybertivity.Data.Management;
using Cybertivity.Data.Management.Common;

namespace Cybertivity.Data.Management.Sql2k {

	#region Enumerations
	/// <summary>
	/// A range of table-level locking hints can be specified using the SELECT, INSERT, UPDATE, and DELETE statements to direct Microsoft® SQL Server™ 2000 to the type of locks to be used. Table-level locking hints can be used when a finer control of the types of locks acquired on an object is required. These locking hints override the current transaction isolation level for the session
	/// </summary>
	public enum Sql2kLockingHintsForSelect{
		Unspecified,
		/// <summary>
		/// Hold a shared lock until completion of the transaction instead of releasing the lock as soon as the required table, row, or data page is no longer required. HOLDLOCK is equivalent to SERIALIZABLE.
		/// </summary>
		HoldLock,
		/// <summary>
		/// Do not issue shared locks and do not honor exclusive locks. When this option is in effect, it is possible to read an uncommitted transaction or a set of pages that are rolled back in the middle of a read. Dirty reads are possible. Only applies to the SELECT statement.
		/// </summary>
		NoLock,  //
		/// <summary>
		/// Use page locks where a single table lock would usually be taken.
		/// </summary>
		PageLock,
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the READ COMMITTED isolation level. By default, SQL Server 2000 operates at this isolation level.
		/// </summary>
		ReadCommitted,
		/// <summary>
		/// READPAST
		/// </summary>
		ReadPast,  //
		/// <summary>
		/// Equivalent to NOLOCK.
		/// </summary>
		ReadUncommitted, //
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the REPEATABLE READ isolation level. 
		/// </summary>
		RepeatableRead,
		/// <summary>
		/// Use row-level locks instead of the coarser-grained page- and table-level locks.
		/// </summary>
		RowLock,
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the SERIALIZABLE isolation level. Equivalent to HOLDLOCK.
		/// </summary>
		Serializable,
		/// <summary>
		/// Use a table lock instead of the finer-grained row- or page-level locks. SQL Server holds this lock until the end of the statement. However, if you also specify HOLDLOCK, the lock is held until the end of the transaction.
		/// </summary>
		TabLock,
		/// <summary>
		/// Use an exclusive lock on a table. This lock prevents others from reading or updating the table and is held until the end of the statement or transaction.
		/// </summary>
		TabLockX,
		/// <summary>
		/// Use update locks instead of shared locks while reading a table, and hold locks until the end of the statement or transaction. UPDLOCK has the advantage of allowing you to read data (without blocking other readers) and update it later with the assurance that the data has not changed since you last read it.
		/// </summary>
		UpdLock,
		/// <summary>
		/// Use an exclusive lock that will be held until the end of the transaction on all data processed by the statement. This lock can be specified with either PAGLOCK or TABLOCK, in which case the exclusive lock applies to the appropriate level of granularity.
		/// </summary>
		XLock
	}


	/// <summary>
	/// A range of table-level locking hints can be specified using the SELECT, INSERT, UPDATE, and DELETE statements to direct Microsoft® SQL Server™ 2000 to the type of locks to be used. Table-level locking hints can be used when a finer control of the types of locks acquired on an object is required. These locking hints override the current transaction isolation level for the session
	/// </summary>
	public enum Sql2kLockingHintsForNonSelect{
		Unspecified,
		/// <summary>
		/// Hold a shared lock until completion of the transaction instead of releasing the lock as soon as the required table, row, or data page is no longer required. HOLDLOCK is equivalent to SERIALIZABLE.
		/// </summary>
		HoldLock,
		/// <summary>
		/// Use page locks where a single table lock would usually be taken.
		/// </summary>
		PageLock,
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the READ COMMITTED isolation level. By default, SQL Server 2000 operates at this isolation level.
		/// </summary>
		ReadCommitted,
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the REPEATABLE READ isolation level. 
		/// </summary>
		RepeatableRead,
		/// <summary>
		/// Use row-level locks instead of the coarser-grained page- and table-level locks.
		/// </summary>
		RowLock,
		/// <summary>
		/// Perform a scan with the same locking semantics as a transaction running at the SERIALIZABLE isolation level. Equivalent to HOLDLOCK.
		/// </summary>
		Serializable,
		/// <summary>
		/// Use a table lock instead of the finer-grained row- or page-level locks. SQL Server holds this lock until the end of the statement. However, if you also specify HOLDLOCK, the lock is held until the end of the transaction.
		/// </summary>
		TabLock,
		/// <summary>
		/// Use an exclusive lock on a table. This lock prevents others from reading or updating the table and is held until the end of the statement or transaction.
		/// </summary>
		TabLockX,
		/// <summary>
		/// Use update locks instead of shared locks while reading a table, and hold locks until the end of the statement or transaction. UPDLOCK has the advantage of allowing you to read data (without blocking other readers) and update it later with the assurance that the data has not changed since you last read it.
		/// </summary>
		UpdLock,
		/// <summary>
		/// Use an exclusive lock that will be held until the end of the transaction on all data processed by the statement. This lock can be specified with either PAGLOCK or TABLOCK, in which case the exclusive lock applies to the appropriate level of granularity.
		/// </summary>
		XLock
	}


	public enum TableType{
		Unknown,
		SystemTable,
		Table,
		View
	}

	#endregion Enumerations

	/// <summary>
	/// A SQL Server 2000 implementation of the IDBTableInfo interface
	/// </summary>
	[Serializable]
	public class Sql2kTableInfo : IDBTableInfo {
		protected TableType _tableType = TableType.Unknown;
		protected string _tableName;
		protected Sql2kColumnInfoCollection _columnInfos = null;
		protected Sql2kUniqueKeyCollection _uniqueKeys = null;

		private Sql2kTableInfo() {}

		public Sql2kTableInfo (string TableName ) {
			if (TableName == null)
				throw new ArgumentNullException("TableName");

			this._tableName = TableName;
		}

		internal Sql2kTableInfo
			(string TableName, SqlConnection Connection)
		{
			if (TableName == null)
				throw new ArgumentNullException("TableName");

			this._tableName = TableName;
			this._columnInfos = new Sql2kColumnInfoCollection(TableName, Connection);
			this._uniqueKeys = new Sql2kUniqueKeyCollection(TableName, Connection);
		}

#region " Interface Implementations "
		string IDBTableInfo.TableName
		{get{return this.TableName;}}

		DBColumnInfoCollection IDBTableInfo.ColumnInfos
		{get{return this.ColumnInfos;}}

		DBUniqueKeyCollection IDBTableInfo.UniqueKeys
		 {get{return this.UniqueKeys;}}
#endregion

		public TableType Type {
			get{
				return this._tableType;
			}
			set{
				this._tableType = value;
			}
		}

		public string TableName
		{get{return this._tableName;}}

		public Sql2kColumnInfoCollection ColumnInfos
		{get{return this._columnInfos;}}

		public Sql2kUniqueKeyCollection UniqueKeys
		{get{return this._uniqueKeys;}}

	}
}
