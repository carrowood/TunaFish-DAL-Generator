using System;
using System.Collections;
using System.Windows.Forms;

namespace Cybertivity.DAL.Generator.Project {
	/// <summary>
	/// This allows the user to persist their settings for a database
	/// </summary>
	[Serializable]
	public class Settings {
		#region Member Variables
		private string _filePath = string.Empty;
		private Hashtable _miscSettings = new Hashtable();
		private Hashtable _tableOptions = new Hashtable();
		private const int version = 1;
		#endregion Member Variables

		public Settings(string dbServer, string dbName) {
			_miscSettings.Add("AppVersion", Application.ProductVersion);
			_miscSettings.Add("dbServer", dbServer);
			_miscSettings.Add("dbName", dbName);
			_miscSettings.Add("fileVersion",version);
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

		public string DBServer{
			get{
				return (string) _miscSettings["dbServer"];
			}
		}

		public string DBName{
			get{
				return (string) _miscSettings["dbName"];
			}
		}

		/// <summary>
		/// Gets the version of the the format used
		/// </summary>
		public string FormatVersion{
			get{
				return (string) _miscSettings["fileVersion"];
			}
		}

		/// <summary>
		/// The version of the exe that saved this file
		/// </summary>
		public string AppVersion{
			get{
				return (string) _miscSettings["AppVersion"];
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
