#test
using System;
using Cybertivity.CacheLib;
using System.Configuration;

namespace Cybertivity.CacheLib {
	/// <summary>
	/// This class is a cache of the configurable options for a cache
	/// for each type of object. It reads the values for each cache
	/// parameter from a config file.
	/// 
	/// NOTE: You MUST set "EnableUserConfiguration" to true if you want the application to 
	/// check the config file.  This allows the developer to disallow the user configuration
	/// of the caches.  It is defaulted to "false"
	/// </summary>
	//TODO: Add a hashmap of classes that the developer explixitly allows the user to configure
	public class CacheProperties : ICachedObject {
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
		private CacheProperties(string cachedObjectName) {
			if( ! _cacheInitialized){
				//these settings are for the cache of "CacheProperties" objects
				//they have nothing to do with the above member variables
				//TODO: Make these configurable in the config file too
				_localCache.Enabled = true;
				_localCache.UsePopularCaching = false;
				_localCache.MaxItems = 0; //unlimited
				_localCache.UnusedThreshold = 0;  //in minutes
				_localCache.MaxLife = 3; //in minutes
				_cacheInitialized = true;
			}
			_cachedObjectName = cachedObjectName;

			if(_enableUserConfiguration){
				//read the app.config file
				string temp;

				temp = ConfigurationSettings.AppSettings.Get(cachedObjectName+"Enabled") ;
				if(temp==null || temp=="1"){
					_enabled = true;
				}else{
					_enabled = false;
				}

				temp = ConfigurationSettings.AppSettings.Get(cachedObjectName+"UsePopularCaching");
				if(temp==null || temp=="1"){
					_usePopularCaching = true;
				}else{
					_usePopularCaching = false;
				}

				temp = ConfigurationSettings.AppSettings.Get(cachedObjectName+"MaxItems");
				try{
					_maxItems = Convert.ToInt32(temp);
				}catch{}

				temp = ConfigurationSettings.AppSettings.Get(cachedObjectName+"UnusedThreshold");
				try{
					_unusedThreshold = Convert.ToInt32(temp);
				}catch{}

				temp = ConfigurationSettings.AppSettings.Get(cachedObjectName+"MaxLife");
				try{
					_maxLife = Convert.ToInt32(temp);
				}catch{}

				//add to cache
				_localCache.cache(_cachedObjectName,this);
			}

		}

		#endregion Constructors

		#region Methods
		public static CacheProperties GetInstance(string cachedObjectName) {
			//get from cache if it exists
			CacheProperties cp = (CacheProperties) _localCache.queryCache(cachedObjectName);
			if(cp==null){
				cp = new CacheProperties(cachedObjectName);
			}
			return cp;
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

		#endregion Properties

		#region ICachedObject Impl
		/// <summary>
		/// Returns "Cybertivity.CacheLib.CacheProperties"
		/// </summary>
		/// <returns></returns>
		public string getCacheObjectType(){
			return this.GetType().ToString();
		}

		/// <summary>
		/// Returns the name of the class for whom it is storing config information
		/// </summary>
		/// <returns></returns>
		public object getCacheKey(){
			return _cachedObjectName;
		}

		#endregion ICachedObject Impl







	}
}
