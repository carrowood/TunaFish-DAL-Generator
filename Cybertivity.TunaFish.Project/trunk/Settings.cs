using System;
using System.Collections;

namespace Cybertivity.TunaFish
{
	/// <summary>
	/// This allows the user to persist their settings for a database
	/// </summary>
	[Serializable]
	public class Settings
	{
		#region Member Variables
		private string _filePath = string.Empty;
		private Hashtable _miscSettings = new Hashtable();
		private Hashtable _tableOptions = new Hashtable();
		#endregion Member Variables

		public Settings()
		{
			
		}

//		internal Settings(TableOptionsCollection toc) {
//			_tableOptionsCol = toc;
//		}

		/// <summary>
		/// For versioning of a serializable object, you can not change the API.  This allows
		/// us to include generic data with out changing the API.
		/// </summary>
		public Hashtable MiscSettings{
			get {
				return _miscSettings;
			}
			set { _miscSettings = value;
			}
		}

		public string FilePath{
			get {
				return _filePath;
			}
			set { _filePath = value;
			}
		}

		public void AddSetting(string tableName, string settingName, object settingValue){
			Hashtable settings = (Hashtable) _tableOptions[tableName];
			if(settings==null){
				settings = new Hashtable();
				_tableOptions.Add(tableName,settings);
			}
			settings[settingName]=settingValue;
		}

		public string GetSetting(string tableName, string settingName){
			Hashtable settings = (Hashtable) _tableOptions[tableName];
			if(settings==null){
				return string.Empty;
			}else{
				return (string) settings[settingName];
			}
		}

		public int TableCount{
			get{
				return _tableOptions.Count;
			}
		}

		public Hashtable TableSettings{
			get{
				return _tableOptions;
			}
		}
//
//		internal TableOptionsCollection TableOptionsCollection{
//			get {
//				return _tableOptionsCol;
//			}
//			set { _tableOptionsCol = value;
//			}
//		}
		
	}
}
