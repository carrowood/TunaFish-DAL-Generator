using System;
using System.Collections;

namespace Cybertivity.Data.Management.Common {
	/// <summary>
	/// An abstract class that is used to build platform-specific
	/// ColumnInfoCollection classes that can be used with applications
	/// designed to handle Cybertivity.Data.Management.Common generic class interfaces.
	/// 
	/// Internally inherits the System.Collections.Hashtable class for storing
	/// the IDBColumnInfo items.
	/// </summary>
	[Serializable]
	public 
		class DBColumnInfoCollection : IDictionary, ICollection, IEnumerable, ICloneable {
		protected Hashtable innerHash;
		
		#region "Constructors"
		public  DBColumnInfoCollection() {
			innerHash = new Hashtable();
		}
		public DBColumnInfoCollection(DBColumnInfoCollection original) {
			innerHash = new Hashtable (original.innerHash);
		}
		public DBColumnInfoCollection(IDictionary dictionary) {
			innerHash = new Hashtable (dictionary);
		}

		public DBColumnInfoCollection(int capacity) {
			innerHash = new Hashtable(capacity);
		}

		public DBColumnInfoCollection(IDictionary dictionary, float loadFactor) {
			innerHash = new Hashtable(dictionary, loadFactor);
		}

		public DBColumnInfoCollection(IHashCodeProvider codeProvider, IComparer comparer) {
			innerHash = new Hashtable (codeProvider, comparer);
		}

		public DBColumnInfoCollection(int capacity, int loadFactor) {
			innerHash = new Hashtable(capacity, loadFactor);
		}

		public DBColumnInfoCollection(IDictionary dictionary, IHashCodeProvider codeProvider, IComparer comparer) {
			innerHash = new Hashtable (dictionary, codeProvider, comparer);
		}
		
		public DBColumnInfoCollection(int capacity, IHashCodeProvider codeProvider, IComparer comparer) {
			innerHash = new Hashtable (capacity, codeProvider, comparer);
		}

		public DBColumnInfoCollection(IDictionary dictionary, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer) {
			innerHash = new Hashtable (dictionary, loadFactor, codeProvider, comparer);
		}

		public DBColumnInfoCollection(int capacity, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer) {
			innerHash = new Hashtable (capacity, loadFactor, codeProvider, comparer);
		}

		
#endregion

		#region Implementation of IDictionary
		public DBColumnInfoCollectionEnumerator GetEnumerator() {
			return new DBColumnInfoCollectionEnumerator(this);
		}
        
		System.Collections.IDictionaryEnumerator IDictionary.GetEnumerator() {
			return new DBColumnInfoCollectionEnumerator(this);
		}
		
		IEnumerator IEnumerable.GetEnumerator() {
			return GetEnumerator();
		}

		public void Remove(string key) {
			innerHash.Remove (key);
		}
		void IDictionary.Remove(object key) {
			Remove ((string)key);
		}

		public bool Contains(string key) {
			return innerHash.Contains(key);
		}
		bool IDictionary.Contains(object key) {
			return Contains((string)key);
		}

		public void Clear() {
			innerHash.Clear();		
		}

		public void Add(string key, IDBColumnInfo value) {
			innerHash.Add (key, value);
		}
		void IDictionary.Add(object key, object value) {
			Add ((string)key, (IDBColumnInfo)value);
		}

		public bool IsReadOnly {
			get {
				return innerHash.IsReadOnly;
			}
		}

		public IDBColumnInfo this[string key] {
			get {
				return (IDBColumnInfo) innerHash[key];
			}
			set {
				innerHash[key] = value;
			}
		}
		object IDictionary.this[object key] {
			get {
				return this[(string)key];
			}
			set {
				this[(string)key] = (IDBColumnInfo)value;
			}
		}
        
		public System.Collections.ICollection Values {
			get {
				return innerHash.Values;
			}
		}

		public System.Collections.ICollection Keys {
			get {
				return innerHash.Keys;
			}
		}

		public bool IsFixedSize {
			get {
				return innerHash.IsFixedSize;
			}
		}
		#endregion

		#region Implementation of ICollection
		public void CopyTo(System.Array array, int index) {
			innerHash.CopyTo (array, index);
		}

		public bool IsSynchronized {
			get {
				return innerHash.IsSynchronized;
			}
		}

		public int Count {
			get {
				return innerHash.Count;
			}
		}

		public object SyncRoot {
			get {
				return innerHash.SyncRoot;
			}
		}
		#endregion

		#region Implementation of ICloneable
		public DBColumnInfoCollection Clone() {
			DBColumnInfoCollection clone = new DBColumnInfoCollection();
			clone.innerHash = (Hashtable) innerHash.Clone();
			
			return clone;
		}
		object ICloneable.Clone() {
			return Clone();
		}
		#endregion
		
		#region "HashTable Methods"
		public bool ContainsKey (string key) {
			return innerHash.ContainsKey(key);
		}
		public bool ContainsValue (IDBColumnInfo value) {
			return innerHash.ContainsValue(value);
		}
		public static DBColumnInfoCollection Synchronized(DBColumnInfoCollection nonSync) {
			DBColumnInfoCollection sync = new DBColumnInfoCollection();
			sync.innerHash = Hashtable.Synchronized(nonSync.innerHash);

			return sync;
		}
		#endregion

		internal Hashtable InnerHash {
			get {
				return innerHash;
			}
		}
	}
	
	public class DBColumnInfoCollectionEnumerator : IDictionaryEnumerator {
		private IDictionaryEnumerator innerEnumerator;
			
		internal DBColumnInfoCollectionEnumerator (DBColumnInfoCollection enumerable) {
			innerEnumerator = enumerable.InnerHash.GetEnumerator();
		}

		#region Implementation of IDictionaryEnumerator
		public string Key {
			get {
				return (string)innerEnumerator.Key;
			}
		}
		object IDictionaryEnumerator.Key {
			get {
				return Key;
			}
		}


		public IDBColumnInfo Value {
			get {
				return (IDBColumnInfo)innerEnumerator.Value;
			}
		}
		object IDictionaryEnumerator.Value {
			get {
				return Value;
			}
		}

		public System.Collections.DictionaryEntry Entry {
			get {
				return innerEnumerator.Entry;
			}
		}

		#endregion

		#region Implementation of IEnumerator
		public void Reset() {
			innerEnumerator.Reset();
		}

		public bool MoveNext() {
			return innerEnumerator.MoveNext();
		}

		public object Current {
			get {
				return innerEnumerator.Current;
			}
		}
		#endregion
	}

}