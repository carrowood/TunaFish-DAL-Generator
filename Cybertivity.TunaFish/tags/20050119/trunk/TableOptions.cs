using System;

namespace Cybertivity.DAL.Generator
{
	[Serializable]
	/// <summary>
	/// An internal class used to represent a table by its name and all
	/// of the options that have been assigned for that table
	/// </summary
	internal class TableOptions
	{
		private string _name = null;
		private string _className = null;

		private bool _genBase = true;
		private bool _genUser = false;

		private bool _genCollection = false;

		public TableOptions(string TableName)
			: this(TableName, "", true, true, false, false) {}
		public TableOptions
			(string TableName,
			string ClassName,
			bool GenDBClass,
			bool GenDotNetClass,
			bool GenUserClass,
			bool GenCollectionClass)
		{
			if (TableName == null)
				throw new ArgumentNullException("TableName");
			if (ClassName == null)
				throw new ArgumentNullException("ClassName");
			if (TableName.Length == 0)
				throw new ArgumentException
					("TableName cannot be zero-length.", "TableName");

			this._name = TableName;
			this._className = ClassName;
			this._genBase = GenBaseClass;
			this._genUser = GenUserClass;
			this._genCollection = GenCollectionClass;
		}

		public string Name
		{
			get {return this._name;}
		}

		public string ClassName
		{
			get {return this._className;}
			set
			{
				if (value == null) throw new NullReferenceException();
				this._className = value;
			}
		}

		public bool GenBaseClass
		{
			get {return this._genBase;}
			set {this._genBase = value;}
		}

		public bool GenUserClass
		{
			get {return this._genUser;}
			set {this._genUser = value;}
		}

		public bool GenCollectionClass
		{
			get {return this._genCollection;}
			set {this._genCollection = value;}
		}
	}
}
