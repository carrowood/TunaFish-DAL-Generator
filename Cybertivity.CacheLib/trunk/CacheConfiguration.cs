using System;
using Cybertivity.CacheLib;
using System.Configuration;
using System.Collections.Specialized;

namespace Cybertivity.CacheLib {
	/// <summary>
	/// This class is a cache of the configurable options for a cache
	/// for each type of object. It reads the values for each cache
	/// parameter from a config file.  It is cached itself to prevent
	/// reading the config file everytime it is called.
	/// 
	/// NOTE: You MUST set "EnableUserConfiguration" to true if you want the application to 
	/// check the config file.  This allows the developer to disallow the user configuration
	/// of the caches.  It is defaulted to "false"
	/// </summary>
	//TODO: Add a hashmap of classes that the developer explixitly allows the user to configure
	public class CacheConfiguration : ICachedObject {
		#region Local Members
		private static ObjectCache _localCache = new ObjectCache(true);
		private static bool _enableUserConfiguration = false;
		private static bool _cacheInitialized = false;
		private string _cachedObjectName = null;
		//defaults for new classes added to the cache
		private bool _enabled = false;
		private bool _usePopularCaching = true;
		private int _maxItems = 10;
		private int _unusedThreshold = 10;
		private int _maxLife = 10;
		#endregion Local Members

		#region Constructors
		private CacheConfiguration(string cachedObjectName) {
			if( ! _cacheInitialized){
				//these settings are for the cache of "CacheConfiguration" objects
				//which are defined in the app.config file.
				//they have nothing to do with the above member variables
				//TODO: Make these configurable in the config file too
				_localCache.Enabled = true;
				_localCache.UsePopularCaching = false;
				_localCache.MaxItems = 0; //unlimited; we want one for every class cached, regardless...
				_localCache.UnusedThreshold = 0;  //in minutes;
				_localCache.MaxLife = 3; //in minutes; also known as the refreshrate; can be overridden from appsettings
				SetConfigurationRefreshRate();
				ReadCacheDefaults();
				_cacheInitialized = true;
			}
			_cachedObjectName = cachedObjectName + "Cache";  // like AddressCache

			try{
				if(_enableUserConfiguration){
					//read the app.config file
					string temp;

					NameValueCollection values = (NameValueCollection) ConfigurationSettings.GetConfig(_cachedObjectName);

					if(values!=null){
						temp = (string)values["Enabled"];
						if(temp=="1"){
							_enabled = true;
						}else if(temp!=null){
							_enabled = false;
						}

						temp = (string)values["UsePopularCaching"];
						if(temp=="1"){
							_usePopularCaching = true;
						}else if(temp!=null){
							_usePopularCaching = false;
						}

						temp = (string)values["MaxItems"];
						try{
							if(temp!=null) _maxItems = Convert.ToInt32(temp);
						}catch{}

						temp = (string)values["UnusedThreshold"];
						try{
							if(temp!=null) _unusedThreshold = Convert.ToInt32(temp);
						}catch{}

						temp = (string)values["MaxLife"];
						try{
							if(temp!=null) _maxLife = Convert.ToInt32(temp);
						}catch{}
					}

					//add to cache
					_localCache.Cache(_cachedObjectName,this);
				}
			}catch(ConfigurationException ce){
				throw new CacheLibException("Error while trying to read the \""+_cachedObjectName+"\" " +
					"section of the configuration file.  Please check this file for " +
					"correct syntax. Error:" + ce.Message);
			}

		}

		#endregion Constructors

		#region Methods
		
		/// <summary>
		/// Reads the rate to reread the cache settings for each class from the appsettings
		/// </summary>
		private void SetConfigurationRefreshRate(){
			try{
				string refreshRateString = ConfigurationSettings.AppSettings.Get("CacheConfigurationRefresh");
				int refreshRate;
				try{
					refreshRate = Convert.ToInt32(refreshRateString);
					if(refreshRate>0){
						_localCache.MaxLife = refreshRate; //in minutes
					}
				}catch{}
			}catch(ConfigurationException ce){
				throw new CacheLibException("Error while trying to read the \"CacheConfigurationRefresh\" key " +
					"from the \"AppSettings\" section of the configuration file.  Please check this file for " +
					"correct syntax. Error:" + ce.Message);
			}
		}

		public static CacheConfiguration GetInstance(string cachedObjectName) {
			//get from cache if it exists
			bool isHit = false;
			CacheConfiguration cp = (CacheConfiguration) _localCache.QueryCache(cachedObjectName, out isHit);
			if(cp==null){
				cp = new CacheConfiguration(cachedObjectName);
			}
			return cp;
		}

		/// <summary>
		/// Sets the default values for all new cached items from the values specified
		/// in the app config file
		/// </summary>
		private void ReadCacheDefaults(){
			try{
				if(_enableUserConfiguration){
					//read the app.config file
					string temp;

					NameValueCollection values = (NameValueCollection) ConfigurationSettings.GetConfig("CacheDefaults");

					if(values!=null){
						temp = (string)values["Enabled"];
						if(temp=="1"){
							_enabled = true;
						}else if(temp!=null){
							_enabled = false;
						}

						temp = (string)values["UsePopularCaching"];
						if(temp=="1"){
							_usePopularCaching = true;
						}else if(temp!=null){
							_usePopularCaching = false;
						}

						temp = (string)values["MaxItems"];
						try{
							if(temp!=null) _maxItems = Convert.ToInt32(temp);
						}catch{}

						temp = (string)values["UnusedThreshold"];
						try{
							if(temp!=null) _unusedThreshold = Convert.ToInt32(temp);
						}catch{}

						temp = (string)values["MaxLife"];
						try{
							if(temp!=null) _maxLife = Convert.ToInt32(temp);
						}catch{}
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

		public bool Enabled {
			get {return this._enabled;}
			set {this._enabled = value;	}
		}
		public bool UsePopularCaching {
			get {return this._usePopularCaching;}
			set {this._usePopularCaching = value;	}
		}
		public int MaxItems {
			get {return this._maxItems;}
			set {this._maxItems = value;	}
		}
		public int UnusedThreshold {
			get {return this._unusedThreshold;}
			set {this._unusedThreshold = value;	}
		}
		public int MaxLife {
			get {return this._maxLife;}
			set {this._maxLife = value;	}
		}
		/// <summary>
		/// Set this to true and the application will set cache 
		/// parameters from the app.config file.  Defaults to false;
		/// </summary>
		public static bool EnableUserCacheConfiguration {
			get {return _enableUserConfiguration;}
			set {_enableUserConfiguration = value;	}
		}

		/// <summary>
		/// The rate to reread the cache settings for each class from the config file
		/// Defaults to 3.
		/// </summary>
		public static int CacheConfigurationRefreshRate{
			get{
				return _localCache.MaxLife;
			}
			set{
				_localCache.MaxLife = value;
			}
		}


		#endregion Properties

		#region ICachedObject Impl
		/// <summary>
		/// Returns "Cybertivity.CacheLib.CacheConfiguration"
		/// </summary>
		/// <returns></returns>
		public string GetCacheObjectType(){
			return this.GetType().ToString();
		}

		/// <summary>
		/// Returns the name of the class for whom it is storing config information
		/// </summary>
		/// <returns></returns>
		public object GetCacheKey(){
			return _cachedObjectName;
		}

		#endregion ICachedObject Impl







	}
}
