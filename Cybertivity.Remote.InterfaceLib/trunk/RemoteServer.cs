using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Net;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Http;
using System.Runtime.Remoting.Channels.Tcp;
using System.Collections.Specialized;
using System.Security.Principal;

namespace Cybertivity.Remote.InterfaceLib
{
	/// <summary>
	/// Represents a remote Datalayer.
	/// </summary>
	public class RemoteServer : IDisposable
	{
		#region Local Members

		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);		
		private string _URL;
		private bool _useBinaryFormatter = false;
		private bool _useTCPChannel = false;
		private float _weight;
		private bool _useIntegratedAuth = false;
		private ulong _useCount = 0;
		private ulong _requests = 0;
		private ulong _timeoutMs = 60000;
		private byte _maxAllowedConsecutiveFailures = 0; //0 to 255
		private ushort _secondsBeforeRetryAfterOffline = 90; //0 to 65,535
		private byte _consecutiveFailures = 0;	//0 to 255
		private DateTime _removedFromService = DateTime.MinValue;

		private static bool _isChannelRegistered = false;

		// Track whether Dispose has been called.
		private bool disposed = false;

		#endregion Local Members

		#region Properties
		/// <summary>
		/// The URL that this server should connect to.  Here is an example:
		/// http://192.168.0.50:1234/DBHelper.soap
		/// </summary>
		public string URL {
			get { return _URL; }
			set { _URL = value ;
			}
		} 

		/// <summary>
		/// Weight refers to what percentage of *requests* will be sent to a server. 
		/// Weight can be any float (±1.5 × 10^-45 to ±3.4 × 10^38). The following rules
		/// are used to determine a servers weight:
		/// <list type="bullet">
		/// <item>
		/// each cacheserver has a weight; the default is 0 if not specified
		/// </item><item>
		/// the weight of all cacheservers that are not set to 100 are added; let's refer to this as X.
		/// if n cache servers set to 100, the they are assigned the remaining amount (100-X)/n
		/// </item><item>
		/// a weight of 0 will never be called (disabled)
		/// </item><item>
		/// if the sum of servers not set to 100 is greater than 100 
		/// then all nonzero servers will be set to 100/(number of nonzero servers)
		/// </item><item>
		/// any server set to >100 is 100
		/// </item><item>
		/// if X is less than 100 and there are none that are specified as 100 (or greater) (to make up the difference)
		/// then they ALL will be set to 100/(number of nonzero servers)
		/// </item></list>
		/// </summary>
		public float Weight {
			get { return _weight; }
			set { _weight = value ;
			}
		} 

		/// <summary>
		/// MaxAllowedConsecutiveFailures can be 0-255;  0 means to never take the server offline		
		/// </summary>
		public byte MaxAllowedConsecutiveFailures {
			get { return _maxAllowedConsecutiveFailures; }
			set { _maxAllowedConsecutiveFailures = value ;
			}
		} 

		/// <summary>
		/// SecondsBeforeRetryAfterOffline can be 0-255 (Default=90); To request an inifinite time-out period, specify -1.
		/// </summary>
		public ushort SecondsBeforeRetryAfterOffline {
			get { return _secondsBeforeRetryAfterOffline; }
			set { _secondsBeforeRetryAfterOffline = value ;
			}
		} 

		internal ulong UseCount{
			get{
				return _useCount;
			}
			set{
				_useCount=value;
			}
		} 

		internal ulong Requests{
			get{
				return _requests;
			}
			set{
				_requests=value;
			}
		}   

		/// <summary>
		/// When the remote server is running in IIS, this allows IIS to authenticate the client by 
		/// its Windows credentials.
		/// </summary>
		public bool UseIntegratedAuth{
			get{ return _useIntegratedAuth;}
			set{_useIntegratedAuth=value;}
		}

		/// <summary>
		/// Specifies whether or not to send binary data instead of SOAP.  If this is changed,
		/// check the url.  The server may use "*.bin" for binary or "*.doap" for soap.  Contact
		/// the operator of the remote server to figure out which you should use.
		/// </summary>
		public bool UseBinaryFormatter{
			get{ return _useBinaryFormatter;}
			set{_useBinaryFormatter=value;}
		}

		/// <summary>
		/// Specifies whether or not to use TCP instead of http.  The URL is not altered
		/// and should match the defined protocol.
		/// </summary>
		public bool UseTCPChannel{
			get{ return _useTCPChannel;}
			set{_useTCPChannel=value;}
		}

		/// <summary>
		/// The number of milliseconds the server will take before timing out
		/// on a bad connection.   This value is only respected when using HTTP (not TCP)
		/// Default: 60000 ms
		/// </summary>
		public ulong Timeout{
			get{
				return _timeoutMs;
			}
			set{
				_timeoutMs=value;
			}
		} 

		internal byte ConsecutiveFailures{
			get{
				return _consecutiveFailures;
			}
			set{
				_consecutiveFailures=value;
			}
		}

		//if not enabled (weight==0) then its not online
		internal bool Online{
			get{
				if(_weight==0) return false;
				if(_removedFromService==DateTime.MinValue) return true;

				bool online = DateTime.Now > 
					_removedFromService.Add(
					new TimeSpan(0,0,0,_secondsBeforeRetryAfterOffline,0)
					);

				if(online) {
					_removedFromService=DateTime.MinValue;
					Debug.WriteLine("CacheServer:Online: Marking server online: " + _URL);
				}

				return online;
			}
			set{
				if(value){
					_removedFromService=DateTime.MinValue;
				}else{
					//mark offline
					_consecutiveFailures = 0;
					_removedFromService=DateTime.Now;
				}
			}
		}

		#endregion Properties

		#region Methods
/*
		internal IRemoteDBObjectData RetrieveFromRemoteCache(
			string assemblyName, 
			string typeName){

			if(!Online) return null;

			if(_factory==null){
				//this does NOT connect to the server yet
				_factory = (IDBObjectDataFactory) Activator.GetObject(
					typeof(IDBObjectDataFactory), _URL);

				if(_factory==null){
					Debug.WriteLine("Failed to create Factory!");
				}
			}
			_factoryTimeoutSet = SetTimeOut(_factory,_factoryTimeoutSet);

			//here we connect to the server
			IRemoteDBObjectData obj = _factory.GetDBObjectDataReference(	assemblyName, typeName);

			_remoteObjectTimeoutSet = SetTimeOut(obj,_remoteObjectTimeoutSet);

			return obj;
		}
*/

		internal DataSet ExecuteDataset(string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteDataset(spName, spParams);
		}

		internal DataSet ExecuteDataset(string cacheName, string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteDataset(cacheName, spName, spParams);
		}

		internal int ExecuteNonQuery(string cacheName, string spName, object[] spParams){
			if(!Online) return int.MinValue;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteNonQuery(spName, spParams);
		}

		internal object ExecuteScalar(string cacheName, string spName, object[] spParams){
			if(!Online) return null;
			IDBHelper remoteDBHelper = GetDBHelper();
			return remoteDBHelper.ExecuteScalar(spName, spParams);
		}


		internal float GetUsage(ulong totalUses){
			if(_useCount==0)
				return 0;
			float rtnVal = ((float)(_useCount) / (float)totalUses );
			rtnVal = rtnVal * 100F;
			return rtnVal;
		}

		internal float GetRequests(ulong totalRequests){
			if(_requests==0)
				return 0;
			float rtnVal = ((float)(_requests) / (float)totalRequests );
			rtnVal = rtnVal * 100F;
			return rtnVal;
		}

		private IDBHelper GetDBHelper(){
			if(!Online) return null;

			if(! _isChannelRegistered){

				IChannel chnl = null;
				IClientChannelSinkProvider clietSink = null;
				IServerChannelSinkProvider serverSink = null;

				ListDictionary channelProperties = new ListDictionary();
				channelProperties.Add("port", 0);//client does not listen
				channelProperties.Add("timeout",_timeoutMs);
				if(_useIntegratedAuth) {
					channelProperties.Add("useDefaultCredentials", _useIntegratedAuth);
					channelProperties["credentials"] = CredentialCache.DefaultCredentials;
				}

				if(_useBinaryFormatter){
					clietSink = new BinaryClientFormatterSinkProvider();
					serverSink = new BinaryServerFormatterSinkProvider();
				}else{
					clietSink = new SoapClientFormatterSinkProvider();
					serverSink = new SoapServerFormatterSinkProvider();
				}

				if(_useTCPChannel){
					chnl = new TcpChannel(channelProperties, clietSink, serverSink);
				}else{
					chnl = new HttpChannel(channelProperties, clietSink, serverSink);
				}


				ChannelServices.RegisterChannel(chnl,false);
				/*RemotingConfiguration.RegisterActivatedClientType(
					typeof(DBHelper),
					_URL);*/

				_isChannelRegistered = true;
			}
			/*DBHelper remoteDBHelper = new DBHelper();*/

			_log.Info("Retrieving remote object...");
			_log.Debug("Timeout=" + _timeoutMs 
				+ "; UseIntegratedAuth=" + _useIntegratedAuth
				+ "; URL=" + _URL
				+ "; BinaryFormatter=" + _useBinaryFormatter 
				+ "; TCPChannel=" + _useTCPChannel 
				);
			_log.Debug("ConsoleIdentity: " + WindowsIdentity.GetCurrent().Name);


			IDBHelper remoteDBHelper = (IDBHelper) Activator.GetObject(
				typeof(IDBHelper),_URL);

			return remoteDBHelper;
		}

		#endregion Methods

		#region IDisposable
		// Implement IDisposable.
		// Do not make this method virtual.
		// A derived class should not be able to override this method.
        /// <summary>
        /// Disposes of the instance and frees any memory used.
        /// </summary>
		public void Dispose() {
			Dispose(true);
			// Take yourself off the Finalization queue 
			// to prevent finalization code for this object
			// from executing a second time.
			GC.SuppressFinalize(this);
		}

		// Dispose(bool disposing) executes in two distinct scenarios.
		// If disposing equals true, the method has been called directly
		// or indirectly by a user's code. Managed and unmanaged resources
		// can be disposed.
		// If disposing equals false, the method has been called by the 
		// runtime from inside the finalizer and you should not reference 
		// other objects. Only unmanaged resources can be disposed.
        /// <summary>
        /// Dispose of the object and free any resources used. 
        /// </summary>
        /// <param name="disposing"></param>
		protected virtual void Dispose(bool disposing) {
			// Check to see if Dispose has already been called.
			if(!this.disposed) {
				// If disposing equals true, dispose all managed 
				// and unmanaged resources.
				if(disposing) {
					// Dispose managed resources.
					//Components.Dispose();
					//if(_factory!=null) _factory.Dispose();
					Debug.WriteLine("CacheServer disposing: " + _URL);
				}
				// Release unmanaged resources. If disposing is false, 
				// only the following code is executed.
				//CloseHandle(handle);
				//handle = IntPtr.Zero;
				// Note that this is not thread safe.
				// Another thread could start disposing the object
				// after the managed resources are disposed,
				// but before the disposed flag is set to true.
				// If thread safety is necessary, it must be
				// implemented by the client.

			}
			disposed = true;         
		}

		#endregion IDisposable

		#region Destructor
        /// <summary>
        /// Destructor
        /// </summary>
		~RemoteServer() {
			// Do not re-create Dispose clean-up code here.
			// Calling Dispose(false) is optimal in terms of
			// readability and maintainability.
			// ms-help://MS.VSCC.2003/MS.MSDNQTR.2003FEB.1033/cpguide/html/cpconimplementingdisposemethod.htm
			Dispose(false);
		}
		#endregion Destructor

	}
}
