using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;

using System.Configuration;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Summary description for RemoteServers.
	/// </summary>
	public class RemoteServers {
		#region Local Members

		[XmlArrayAttribute("RemoteServerCollection")]
		public RemoteServer[] KnownRemoteServers;

		//Enabled is not the same as online!
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private static ArrayList _enabledRemoteServers = new ArrayList();
		private static bool _allowUserConfiguration = false;
		private bool _initialized = false;
		private static ulong _useCount = 0;
		private static ulong _requests = 0; //includes calls to offline servers
		private static sbyte _configFileReadAttempts = 0;
		private static sbyte _maxConfigFileReadAttempts = 3;

		private static DateTime _configFileReadTime = DateTime.Now;
		private static DateTime _configFileValuesSet = DateTime.Now;
		private static FileSystemWatcher _configWatcher = null;

		//events
		public event RemoteServerEventHandler ConfigurationReloadSuccess;
		public event RemoteServerEventHandler ConfigurationReloadFailure;

		#endregion Local Members

		#region Constructors
		static RemoteServers(){
			SetupFileWatcher();;
		}
		public RemoteServers(){
			// Direct instantiations forbiden.
			// Do this instead:
			// RemoteServers servers = DataLayer.ReadRemoteServers();
			_configFileValuesSet = _configFileReadTime;
		}
		#endregion Constructors

		#region Properties


		/// <summary>
		/// Whether or not any cache servers are defined and enabled
		/// </summary>
		public bool Enabled{
			get{ 
				InitializeIfNeeded();
				return _enabledRemoteServers.Count>0;
			}
		}

		/// <summary>
		/// Whether or not any servers are online
		/// </summary>
		public bool Online{
			get{ 
				InitializeIfNeeded();				
				for(int i=0; i<_enabledRemoteServers.Count; i++){
					RemoteServer cs = (RemoteServer) _enabledRemoteServers[i];
					if (cs.Online) return true;
				}
				return false;
			}
		}

		/// <summary>
		/// Determines whether a user can enable and configure the use of remote 
		/// cache servers in the app.config file
		/// </summary>
		public static bool AllowUserConfiguration{
			get{
				return _allowUserConfiguration;
			}
			set{
				_allowUserConfiguration = value;
			}
		}

		public int KnownRemoteServerCount{
			get{
				return KnownRemoteServers.Length;
			}
		}

		public static int EnabledRemoteServerCount{
			get{return _enabledRemoteServers.Count;
			}
		}
	
		#endregion Properties

		#region Methods
		private void InitializeIfNeeded(){
			if(!_initialized){
				DistributeWeights();
				_initialized = true;
			}
		}


		private void DistributeWeights(){

			/*
				- each cacheserver has a weight; the default is 0 fi not specified
				- the weight of all cacheservers that are not set to 100 are added; let's refer to this as X.
				- if n cache servers set to 100, the they are assigned the remaining amount (100-X)/n
				- a weight of 0 will never be called (disabled)
				- if the sum of servers not set to 100 is greater than 100 (or equal to?)
				then all nonzero servers will be set to 100/(number of nonzero servers)
				- any server set to >100 is 100
				- if X is less than 100 and there are none that are specified as 100 (or greater) (to make up the difference)
				then they ALL will be set to 100/(number of nonzero servers)

			*/ 

			ArrayList nonSpecifiedWeights = new ArrayList();
			ArrayList specifiedWeights = new ArrayList();
			sbyte nonZeroCount = 0;
			float totalSpecifiedWeight = 0;
			sbyte setTo100Count = 0;

			//sort servers by those that have specific weights assigned and those set to 
			//100 which means "to give a portion of whats left"
			for(sbyte i=0; i<KnownRemoteServers.Length;i++){
				RemoteServer server = KnownRemoteServers[i];
				if(server.Weight>=100){
					nonSpecifiedWeights.Add(server);
					nonZeroCount++;
					setTo100Count++;
				}else if(server.Weight>0){
					specifiedWeights.Add(server);
					nonZeroCount++;
				}
			}

			for(sbyte i=0; i<specifiedWeights.Count;i++){
				RemoteServer server = (RemoteServer) specifiedWeights[i];
				totalSpecifiedWeight += server.Weight;
			}

			if(totalSpecifiedWeight>100){
				//ERROR: treat all servers the same
				float equalWeight = 100/nonZeroCount;
				SetServerGroupToSpecifiedWeight(nonSpecifiedWeights, equalWeight);
				SetServerGroupToSpecifiedWeight(specifiedWeights, equalWeight);
			}else{
				if(setTo100Count>0){
					//divide the remainder amoung those set to 100%
					float remainingWeight = (100-totalSpecifiedWeight)/nonSpecifiedWeights.Count;
					SetServerGroupToSpecifiedWeight(nonSpecifiedWeights, remainingWeight);
				}else{
					//ERROR: treat all servers the same
					float equalWeight = 100/nonZeroCount;
					SetServerGroupToSpecifiedWeight(nonSpecifiedWeights, equalWeight);
					SetServerGroupToSpecifiedWeight(specifiedWeights, equalWeight);
				}
			}

			//housekeeping
			Debug.Indent();
			for(sbyte i=0; i<KnownRemoteServers.Length; i++){
				RemoteServer server = KnownRemoteServers[i];
				if(server.Weight>0){
					_enabledRemoteServers.Add(server);
				}
				_log.Info("Assigning Weight: " + server.URL + ": " + server.Weight + "%");
			}
			Debug.Unindent();
		}


		private static void SetServerGroupToSpecifiedWeight(ArrayList servers, float weight){
			for(sbyte i=0; i<servers.Count;i++){
				RemoteServer server = (RemoteServer) servers[i];
				server.Weight = weight;
			}
		}


		//isSimulated indicates that this is being called because the actual server whoose turn it is
		//happens to be offline
		private RemoteServer GetNextServer(){
			if(! Enabled) 
				return null;

			if(! Online) 
				throw new RemoteServerException("No RemoteServers available! They are either all disabled or unreachable."); 

			_requests++;

			ReloadSettingsIfChanged();

			SortedList candidates = new SortedList();

			//order by percent under utilized, descending (-1)
			for(sbyte i=0; i<_enabledRemoteServers.Count; i++){
				RemoteServer server = (RemoteServer) _enabledRemoteServers[i];
				float requestPercentage = server.GetRequests(_requests);
				float percentUnderUtilized = (server.Weight - requestPercentage) * (-1);
				while(candidates.ContainsKey(percentUnderUtilized)){
					percentUnderUtilized = percentUnderUtilized + 0.001F;
				}
				candidates.Add(percentUnderUtilized, server);
			}

			//return first one online
			for (sbyte i = 0; i < candidates.Count; i++ )  {
				RemoteServer server = (RemoteServer) candidates.GetByIndex(i);
				server.Requests++;

				if(server.Online){
					_useCount++;
					server.UseCount = server.UseCount + 1;  //should this be after debug.write?
					_log.Debug("Usage="
						+ server.GetUsage(_useCount) 
						+ "%; Requests="
						+ server.GetRequests(_requests) 
						+"%; URL=" + server.URL);
					return server;
				}else{
					return GetNextServer();
				}
			}
			//none enabled?  How did we get here?
			return null;
		}

		public DataSet ExecuteDataset(string spName, object[] spParams){
			return ExecuteDataset(string.Empty, spName, spParams);
		}

		public DataSet ExecuteDataset(string cacheName, string spName, object[] spParams){
			ReloadSettingsIfChanged();
			bool success = false;
			while(!success){
				RemoteServer server = GetNextServer();
				if(server==null){
					_log.Debug("RemoteServers.RetrieveFromRemoteCache: RemoteServer was null: " + server.URL);
					continue;
				}
				try{
					DataSet dataSet = null;
					if(cacheName==string.Empty){
						dataSet = server.ExecuteDataset(spName, spParams);
					}else{
						dataSet = server.ExecuteDataset(cacheName, spName, spParams);
					}
					if(dataSet!=null){
						//_log.Debug("RetrieveFromRemoteCache: Remote object retrieved from RemoteServer: " + server.URL);
						success =true;
						return dataSet;
					}else{
						_log.Debug("RetrieveFromRemoteCache: Remote object was null; Is this server down? " + server.URL);
					}	
				}catch(System.Net.Sockets.SocketException ex){
					HandleServerConnectionException(ex, server);
				}catch(System.Net.WebException ex){
					HandleServerConnectionException(ex, server);
				//}catch(Exception ex){
				//	HandleServerConnectionException(ex, server);
				}
			}
			return null;//we will never make it here
		}

		public int ExecuteNonQuery(string cacheName, string spName, object[] spParams){
			ReloadSettingsIfChanged();
			bool success = false;
			while(!success){
				RemoteServer server = GetNextServer();
				if(server==null){
					_log.Debug("RetrieveFromRemoteCache: RemoteServer was null: " + server.URL);
					continue;
				}
				try{
					int i = server.ExecuteNonQuery(cacheName, spName, spParams);
					if(i!= int.MinValue){
						//_log.Debug("RetrieveFromRemoteCache: Remote object retrieved from RemoteServer: " + server.URL);
						success =true;
						return i;
					}else{
						_log.Debug("RetrieveFromRemoteCache: Remote object was null; Is this server down? " + server.URL);
					}	
				}catch(System.Net.Sockets.SocketException ex){
					HandleServerConnectionException(ex, server);
				}catch(System.Net.WebException ex){
					HandleServerConnectionException(ex, server);
				}catch(Exception ex){
					HandleServerConnectionException(ex, server);
				}
			}
			return int.MinValue;//we will never make it here
		}

		public object ExecuteScalar(string cacheName, string spName, object[] spParams){
			ReloadSettingsIfChanged();
			bool success = false;
			while(!success){
				RemoteServer server = GetNextServer();
				if(server==null){
					_log.Debug("RetrieveFromRemoteCache: RemoteServer was null: " + server.URL);
					continue;
				}
				try{
					object obj = server.ExecuteScalar(cacheName, spName, spParams);
					if(obj!=null){
						//_log.Debug("RetrieveFromRemoteCache: Remote object retrieved from RemoteServer: " + server.URL);
						success =true;
						return obj;
					}else{
						_log.Debug("RetrieveFromRemoteCache: Remote object was null; Is this server down? " + server.URL);
					}	
				}catch(System.Net.Sockets.SocketException ex){
					HandleServerConnectionException(ex, server);
				}catch(System.Net.WebException ex){
					HandleServerConnectionException(ex, server);
				}catch(Exception ex){
					HandleServerConnectionException(ex, server);
				}
			}
			return null;//we will never make it here
		}


		private void HandleServerConnectionException(Exception ex, RemoteServer server){
			byte failures = server.ConsecutiveFailures;
			failures++;
			server.ConsecutiveFailures = failures;

			if(server.MaxAllowedConsecutiveFailures == 0){
				_log.Error("RetrieveFromRemoteCache: Server may be down. WILL NOT TAKE OFFLINE! " + server.URL + ": " +ex.GetType().Name + ":"  + ex.Message);
			}else if(server.ConsecutiveFailures >= server.MaxAllowedConsecutiveFailures){
				_log.Error("RetrieveFromRemoteCache: Server may be down. Taking OFFLINE! " + server.URL + ": " +ex.GetType().Name + ":"  + ex.Message);
				server.Online = false;
			}else{
				_log.Warn("RetrieveFromRemoteCache: Server may be down. Will try again " 
					+ (server.MaxAllowedConsecutiveFailures - server.ConsecutiveFailures) 
					+ " times. " + server.URL + ": " +ex.GetType().Name + ":"  + ex.Message);
			}
		}

		private static void SetupFileWatcher(){
			if(_configWatcher==null){
				FileInfo info = new FileInfo(
					AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

				string path = info.DirectoryName;
				string file = info.Name;

				_configWatcher = new FileSystemWatcher(path);
				_configWatcher.Filter = file;
				_configWatcher.NotifyFilter = NotifyFilters.LastWrite;

				_configWatcher.Changed += new FileSystemEventHandler(OnChanged);
				_configWatcher.EnableRaisingEvents = true;
			}
		}

		private static void OnChanged(object source, FileSystemEventArgs e) {
			// Specify what is done when a file is changed
			Debug.WriteLine("RemoteServer.OnChanged: Config file has changed; Reloading...");
			_configFileReadTime = DateTime.Now;
		}

		private void ReloadSettingsIfChanged(){
			if(! _allowUserConfiguration) return;

			try{
				if(_configFileValuesSet<_configFileReadTime){		
					ReloadSettings();
					_configFileValuesSet = DateTime.Now;
					_configFileReadTime = _configFileValuesSet;
					_log.Warn("ReloadSettingsIfChanged: Config file: Reloaded.");

					RemoteServerEventArgs e = new RemoteServerEventArgs("Cache server configuration reloaded.");
					OnConfigurationReloadSuccess(e);
				}

			}catch(Exception ex){
				if(_configFileReadAttempts<_maxConfigFileReadAttempts){
					_configFileReadAttempts++;
					_log.Error("ReloadSettingsIfChanged: Error reading Config file.  Will try "
						+(_maxConfigFileReadAttempts - _configFileReadAttempts)
						+" more times: " + ex.Message);
				}else{
					_configFileReadAttempts = 0;
					_configFileValuesSet = DateTime.Now;
					_configFileReadTime = _configFileValuesSet;
					_log.Error("ReloadSettingsIfChanged: Error reading Config file: Giving up! " + ex.Message);

					RemoteServerEventArgs e = new RemoteServerEventArgs(
						"Cache server configuration could not be reloaded after "
						+ _maxConfigFileReadAttempts
						+ " attempts.");
					OnConfigurationReloadFailure(e);
				}
			}
		}

		private void ReloadSettings(){
			if (! _allowUserConfiguration) return;
			lock(this){
				RemoteServers cs = (RemoteServers) ReadRemoteServers();
				if(cs!=null){

					this.KnownRemoteServers = new RemoteServer[0];
					_enabledRemoteServers = new ArrayList();

					KnownRemoteServers = cs.KnownRemoteServers;
					DistributeWeights();
					_requests = 0;
					_useCount = 0;
				}
			}
		}

		/// <summary>
		/// If AllowUserConfiguration is true then this reads the applications configuration file
		/// for a section called Remote Servers and creates the specified remote servers
		/// </summary>
		/// <returns></returns>
		public  object ReadRemoteServers(){
			if (!_allowUserConfiguration) return new RemoteServers();
			XmlDocument doc = new XmlDocument();
			doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
			XmlNodeList nodes  = doc.GetElementsByTagName("RemoteServers");
			if (nodes.Count > 0) {
				for(int i=0; i<nodes.Count; i++){
					XmlNode n = nodes[i];
					if(n.Name=="RemoteServers"){
						return DeserializeRemoteServers(n);
					}
				}
			}else{
				return null;
			}
			return null;
		}

		private object DeserializeRemoteServers(System.Xml.XmlNode section){
			XPathNavigator nav = section.CreateNavigator ();
			string typename = ( string ) nav.Evaluate ("string(@type)");
			Type t = Type.GetType ( typename );
			XmlSerializer ser = new XmlSerializer (t);
			return ser.Deserialize ( new XmlNodeReader (section));
		}

		private void OnConfigurationReloadSuccess(RemoteServerEventArgs e) {
			if (ConfigurationReloadSuccess != null) { 
				ConfigurationReloadSuccess(this, e);
			}
		}

		private void OnConfigurationReloadFailure(RemoteServerEventArgs e) {
			if (ConfigurationReloadFailure != null) { 
				ConfigurationReloadFailure(this, e);
			}
		}


		#endregion Methods
	}


	// Class that contains the data for 
	// the RemoteServer event. Derives from System.EventArgs.
	//
	public class RemoteServerEventArgs : EventArgs {  
		private readonly string message ;
      
		//Constructor.
		//
		public RemoteServerEventArgs(string message) {
			this.message = message;
		}
      
		// The NumRings property returns the number of rings
		// that the alarm clock has sounded when the alarm event 
		// is generated.
		//
		public string Message {     
			get { return message;}      
		} 
	}

	// Delegate declaration.
	//
	public delegate void RemoteServerEventHandler(object sender, RemoteServerEventArgs e);


}
