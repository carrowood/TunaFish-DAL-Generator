using System;
using System.IO;
using System.Diagnostics;
using Cybertivity.CacheLib;
using System.Configuration;
using System.Collections.Specialized;

namespace Cybertivity.CacheLib {
	/// <summary>
	/// This class is a cache of the configurable options for a cache
	/// for each type of object. It reads the values for each cache
	/// parameter from a config file. 
	/// 
	/// NOTE: Caches are DISABLED by default.  You must explicitly set them to enabled.
	/// 
	/// NOTE: You MUST set "EnableUserConfiguration" to true if you want the application to 
	/// check the config file.  This allows the developer to disallow the user configuration
	/// of the caches.  It is defaulted to "false"
	/// </summary>
	
	//When you call ConfigurationSettings.GetConfig to read the app.config, it caches it and you do not
	//see any updates if you call it again.  This class has a few workarounds.  It manually reads the 
	//config file and watches it with a file watcher to detect changes.
	[Serializable]
	public class CacheConfig {

		#region Local Members

		private static bool _enableUserConfiguration = false;
		private static bool _cacheServerMode = false;
		private static DateTime _configFileReadTime = DateTime.Now;
		private static DateTime _configFileValuesSet = DateTime.Now;
		private int _unusedThreshold = 5; //minutes
		private int _maxLife = 5;  //minutes
		private int _maxItems = 50;
		private bool _enabled = false;
		private bool _usePopularCaching = true;
		private string _cacheName = null;
		private static ConfigFileWatcher _configWatcher = ConfigFileWatcher.GetInstance();

		#endregion Local Members


		static CacheConfig(){
			SetupFileWatcher();;
		}

		internal CacheConfig(string cacheName) {
			_cacheName = cacheName;
			ReadCacheDefaults();		
			ReadSettingsForType();
			_configFileValuesSet = _configFileReadTime;
		}

		#region Methods


		private void Refresh(){
			if(_configFileValuesSet<_configFileReadTime){
				_configFileValuesSet = DateTime.Now;
				//ReadCacheDefaults();		
				ReadSettingsForType();
			}
		}
//
//		private NameValueCollection LoadConfig(string tagName){
//			XmlDocument doc = new XmlDocument();
//			doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
//			XmlNodeList nodes  = doc.GetElementsByTagName(tagName);
//			if (nodes.Count > 0) {
//				return LoadXML(nodes[0]);
//			}else{
//				return new NameValueCollection(0);
//			}
//		}
//
//		private NameValueCollection LoadXML(XmlNode section){
//			NameValueCollection mData = new NameValueCollection();
//			XmlElement root  = (XmlElement)section;
//			foreach(XmlNode node in root.ChildNodes){
//				if(node.Name=="add" && node.Attributes.Count==2){
//					if(node.Attributes[0].Name=="key" && node.Attributes[1].Name == "value"){
//						mData.Add(node.Attributes[0].Value, node.Attributes[1].Value);
//					}
//				}
//			}
//			return mData;
//		}

		private void ReadSettingsForType(){
			string cachedObjectName = _cacheName + "Cache";  // like AddressCache

			try{
				if(_enableUserConfiguration){
					//read the app.config file
					Debug.WriteLine("CacheConfig.ReadSettingsForType: " + cachedObjectName);
					
					//NameValueCollection values = (NameValueCollection) ConfigurationSettings.GetConfig(cachedObjectName);
					NameValueCollection values = _configWatcher.LoadConfig(cachedObjectName);

					if(values!=null){
						SetValuesHelper(values);
					}else{
						Debug.WriteLine("CacheConfig.ReadSettingsForType: No section defined for " + cachedObjectName);
					}

				}
			}catch(ConfigurationException ce){
				throw new CacheLibException("Error while trying to read the \""+ cachedObjectName+"\" " +
					"section of the configuration file.  Please check this file for " +
					"correct syntax. Error:" + ce.Message);
			}

		}


		private void SetValuesHelper(NameValueCollection values){
			string temp = (string)values["Enabled"];
			if(temp=="1"){
				_enabled = true;
				Debug.WriteLine("CacheConfig.SetValuesHelper: Caching=Enabled (" + temp + ")" );
			}else if(temp!=null){
				_enabled = false;
				Debug.WriteLine("CacheConfig.SetValuesHelper: Caching=Disabled (" + temp + ")" );
			}

			temp = (string)values["UsePopularCaching"];
			if(temp=="1"){
				_usePopularCaching = true;
				Debug.WriteLine("CacheConfig.SetValuesHelper: UsePopularCaching is ON" );
				}else if(temp!=null){
				_usePopularCaching = false;
				Debug.WriteLine("CacheConfig.SetValuesHelper: UsePopularCaching is OFF" );
				}

			temp = (string)values["MaxItems"];
			try{
				if(temp!=null){
					_maxItems = Convert.ToInt32(temp);
					Debug.WriteLine("CacheConfig.SetValuesHelper: MaxItems=" + temp);
				}
			}catch{}

			temp = (string)values["UnusedThreshold"];
			try{
				if(temp!=null) {
					_unusedThreshold = Convert.ToInt32(temp);
					Debug.WriteLine("CacheConfig.SetValuesHelper: UnusedThreshold=" + temp);
				}
			}catch{}

			temp = (string)values["MaxLife"];
			try{
				if(temp!=null){
					_maxLife = Convert.ToInt32(temp);
					Debug.WriteLine("CacheConfig.SetValuesHelper: MaxLife=" + temp);
				}
			}catch{}
		}


		private static void SetupFileWatcher(){
			_configWatcher.Changed += new FileSystemEventHandler(OnChanged);

//			// parse the file path and name
//			FileInfo info = new FileInfo(
//				AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
//			string path = info.DirectoryName;
//			string file = info.Name;
//
//			// now set up the filesystemwatcher
//			try{
//				FileSystemWatcher watcher = new FileSystemWatcher(path);
//				watcher.Filter = file;
//				watcher.NotifyFilter = NotifyFilters.LastWrite;
//
//
//				// Add event handlers.
//				watcher.Changed += new FileSystemEventHandler(OnChanged);
////				watcher.Created += new FileSystemEventHandler(OnChanged);
////				watcher.Deleted += new FileSystemEventHandler(OnChanged);
////				watcher.Renamed += new RenamedEventHandler(OnRenamed);
//
//				watcher.EnableRaisingEvents = true;
//
//			}catch (Exception ex){
//				throw new System.Configuration.ConfigurationException( 
//					"Unable to initialize FileSystemWatcher for configuration file", 
//					ex);
//			}
		}


		private static void OnChanged(object source, FileSystemEventArgs e) {
			// Specify what is done when a file is changed
			Debug.WriteLine("CacheConfig.OnChanged: Config file has changed; Reloading...");
			_configFileReadTime = DateTime.Now;
		}


		private void ReadCacheDefaults(){
			try{
				if(_enableUserConfiguration){
					//read the app.config file

					//NameValueCollection values = (NameValueCollection) ConfigurationSettings.GetConfig("CacheDefaults");
					NameValueCollection values = _configWatcher.LoadConfig("CacheDefaults");

					if(values!=null){
						Debug.WriteLine("CacheConfig.ReadCacheDefaults ");
						SetValuesHelper(values);
					}else{
						Debug.WriteLine("CacheConfig.ReadCacheDefaults: Section not found: CacheDefaults");
					}
				}
			}catch(ConfigurationException ce){
				throw new CacheLibException("Error while trying to read the \"CacheDefaults\" " +
					"section of the configuration file.  Please check this file for " +
					"correct syntax. Error:" + ce.Message);
			}
		}


		#endregion Methods

		#region Properties

		/// <summary>
		/// Returns whether or not caching is enabled
		/// If this cache is on a cache server, changes to this value will be ignored.
		/// </summary>
		public bool Enabled {
			get {Refresh(); return this._enabled;}
			set {if (!_cacheServerMode) this._enabled = value;	}
		}

		/// <summary>
		/// If true, the items in the appropriate cache are the n most queried items
		/// If false, then the items in the cache are simply the last n items queried
		/// requested that were not cached.  
		/// If this cache is on a cache server, changes to this value will be ignored.
		/// </summary>
		
		//TODO: Should the popular caching consider number of queries for all time or just 
		//those within the UnusedThreshold limit (or MaxLife limit) ?!?		
		public bool UsePopularCaching {
			get {Refresh(); return this._usePopularCaching;}
			set {if (!_cacheServerMode) this._usePopularCaching = value;	}
		}

		/// <summary>
		/// The maximum number of items to cache. 0 is unlimited.  If unlimited, 
		/// then "Popular Caching" is disabled since it makes no sense.  Also, if you
		/// are lowering this value and the queue is full, some items will be removed from 
		/// the queue.  Which items are removed depends on the "usePopualrCaching" setting.
		/// If this cache is on a cache server, changes to this value will be ignored.
		/// </summary>
		public int MaxItems {
			get {Refresh(); return this._maxItems;}
			set {if (!_cacheServerMode) this._maxItems = value;	}
		}

		/// <summary>
		//// The number of minutes an item will remain in the appropriate cache without 
		//// any requests for it. Set to 0 for unlimited.
		/// If this cache is on a cache server, changes to this value will be ignored.
		/// </summary>
		public int UnusedThreshold {
			get {Refresh(); return this._unusedThreshold;}
			set {if (!_cacheServerMode) this._unusedThreshold = value;	}
		}

		/// <summary>
		//// The maximum number of minutes an item will remain in the appropriate cache 
		//// regardless of all other factors. Set to 0 for unlimited.
		/// If this cache is on a cache server, changes to this value will be ignored.
		/// </summary>
		public int MaxLife {
			get {Refresh(); return this._maxLife;}
			set {if (!_cacheServerMode) this._maxLife = value;	}
		}
		/// <summary>
		/// Set this to true and the application will set cache 
		/// parameters from the app.config file.  Defaults to false;
		/// If this cache is on a cache server, this value will always be true.
		/// </summary>
		public static bool EnableUserCacheConfiguration {
			get {return _enableUserConfiguration;}
			set {
				if (_cacheServerMode) {
					_enableUserConfiguration = true;
				}else{
					_enableUserConfiguration = value;
				}
			}
		}

		internal string CacheName{
			get{
				return _cacheName;
			}
		}

		/// <summary>
		/// Indicates that this cache resides on a cache server.
		/// When true, EnableUserCacheConfiguration is set to true so that the app file on 
		/// the server can be used to adjust cache settings.
		/// Also, most of the properties in this class will no longer be able
		/// to set any parameters for the cache.  This prevents the client from 
		/// manipulating the cache on the server.
		/// This value should be set to true by the cache server (not client code) using reflection.
		/// Once set to true, it can not be disabled.
		/// </summary>
		public static bool CacheServerMode {
			get {return _cacheServerMode;}
			set {
				if (!_cacheServerMode && value) {
					_enableUserConfiguration = true;
					_cacheServerMode = value;
				}
			}
		}


		#endregion Properties
	}
}
