using System;
using System.Collections;

namespace Cybertivity.Data.Management.Common
{
	/// <summary>
	/// An abstract class that is used to build platform-specific
	/// UniqueKeyCollection classes that can be used with applications
	/// designed to handle Cybertivity.Data.Management.Common generic class interfaces.
	/// 
	/// Internally inherits the System.Collections.Hashtable class for storing
	/// the IDBUniqueKey items.
	/// </summary>
	[Serializable]
		public class DBUniqueKeyCollection : IDictionary, ICollection, IEnumerable, ICloneable {
			protected Hashtable innerHash;
		
		#region "Constructors"
			public  DBUniqueKeyCollection() {
				innerHash = new Hashtable();
			}
			public DBUniqueKeyCollection(DBUniqueKeyCollection original) {
				innerHash = new Hashtable (original.innerHash);
			}
			public DBUniqueKeyCollection(IDictionary dictionary) {
				innerHash = new Hashtable (dictionary);
			}

			public DBUniqueKeyCollection(int capacity) {
				innerHash = new Hashtable(capacity);
			}

			public DBUniqueKeyCollection(IDictionary dictionary, float loadFactor) {
				innerHash = new Hashtable(dictionary, loadFactor);
			}

			public DBUniqueKeyCollection(IHashCodeProvider codeProvider, IComparer comparer) {
				innerHash = new Hashtable (codeProvider, comparer);
			}

			public DBUniqueKeyCollection(int capacity, int loadFactor) {
				innerHash = new Hashtable(capacity, loadFactor);
			}

			public DBUniqueKeyCollection(IDictionary dictionary, IHashCodeProvider codeProvider, IComparer comparer) {
				innerHash = new Hashtable (dictionary, codeProvider, comparer);
			}
		
			public DBUniqueKeyCollection(int capacity, IHashCodeProvider codeProvider, IComparer comparer) {
				innerHash = new Hashtable (capacity, codeProvider, comparer);
			}

			public DBUniqueKeyCollection(IDictionary dictionary, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer) {
				innerHash = new Hashtable (dictionary, loadFactor, codeProvider, comparer);
			}

			public DBUniqueKeyCollection(int capacity, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer) {
				innerHash = new Hashtable (capacity, loadFactor, codeProvider, comparer);
			}

		
#endregion

		#region Implementation of IDictionary
			public DBUniqueKeyCollectionEnumerator GetEnumerator() {
				return new DBUniqueKeyCollectionEnumerator(this);
			}
        
			System.Collections.IDictionaryEnumerator IDictionary.GetEnumerator() {
				return new DBUniqueKeyCollectionEnumerator(this);
			}
		
			IEnumerator IEnumerable.GetEnumerator() {
				return GetEnumerator();
			}

			public void Remove(object key) {
				innerHash.Remove (key);
			}
			void IDictionary.Remove(object key) {
				Remove ((object)key);
			}

			public bool Contains(object key) {
				return innerHash.Contains(key);
			}
			bool IDictionary.Contains(object key) {
				return Contains((object)key);
			}

			public void Clear() {
				innerHash.Clear();		
			}

			public void Add(object key, IDBUniqueKey value) {
				innerHash.Add (key, value);
			}
			void IDictionary.Add(object key, object value) {
				Add ((object)key, (IDBUniqueKey)value);
			}

			public bool IsReadOnly {
				get {
					return innerHash.IsReadOnly;
				}
			}

			public IDBUniqueKey this[object key] {
				get {
					return (IDBUniqueKey) innerHash[key];
				}
				set {
					innerHash[key] = value;
				}
			}
			object IDictionary.this[object key] {
				get {
					return this[(object)key];
				}
				set {
					this[(object)key] = (IDBUniqueKey)value;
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
			public DBUniqueKeyCollection Clone() {
				DBUniqueKeyCollection clone = new DBUniqueKeyCollection();
				clone.innerHash = (Hashtable) innerHash.Clone();
			
				return clone;
			}
			object ICloneable.Clone() {
				return Clone();
			}
		#endregion
		
		#region "HashTable Methods"
			public bool ContainsKey (object key) {
				return innerHash.ContainsKey(key);
			}
			public bool ContainsValue (IDBUniqueKey value) {
				return innerHash.ContainsValue(value);
			}
			public static DBUniqueKeyCollection Synchronized(DBUniqueKeyCollection nonSync) {
				DBUniqueKeyCollection sync = new DBUniqueKeyCollection();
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
	
		public class DBUniqueKeyCollectionEnumerator : IDictionaryEnumerator {
			private IDictionaryEnumerator innerEnumerator;
			
			internal DBUniqueKeyCollectionEnumerator (DBUniqueKeyCollection enumerable) {
				innerEnumerator = enumerable.InnerHash.GetEnumerator();
			}

		#region Implementation of IDictionaryEnumerator
			public object Key {
				get {
					return (object)innerEnumerator.Key;
				}
			}
			object IDictionaryEnumerator.Key {
				get {
					return Key;
				}
			}


			public IDBUniqueKey Value {
				get {
					return (IDBUniqueKey)innerEnumerator.Value;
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
